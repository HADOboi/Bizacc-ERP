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
using System.Data.SqlClient;
using System.IO;
using System.Net.Mail;
using System.Reflection;

namespace atACC.ANI.Transactions
{
    public partial class SalesPackingView : SearchFormBase2
    {
        #region Private Variables
        atACCContextEntities db;
        List<Branch> entdepoBranches;
        List<Product> entProducts;
        List<ProductBatch> entProductBatches;
        List<ProductUnit> entProductUnits;
        List<ProductRates> entProductRates;
        List<UserType1> entUserType1;
        List<UserType2> entUserType2;
        List<UserType3> entUserType3;
        List<UserType4> entUserType4;
        List<MultiRate> entMultirates;

        List<SalesPackingProductDTL> entSalesPackingProductDTLs;
        List<SalesPackingProductDTL> entOldSalesPackingProductDTLs;
        List<SalesPackingBoxDTL> entSalesPackingBoxDTLs;
        List<SalesPackingBoxDTL> entOldSalesPackingBoxDTLs;

        List<Party> entParties;
        List<MasterValue> entSalesType;
        List<AccountLedger> entAdjustmentAccounts;
        List<MasterType> entAnalysisTypes;
        List<MasterValue> entAnalysisValues;
        SalesPackingHDR entSalesPackingHDR;
        CommonLibClasses objLib;
        DataGridViewComboBoxEditingControl cb;
        DataGridViewTextBoxEditingControl textbox;
        ANIHelper aniHelper;
        List<AccountLedger> entCashorParty;
        List<AccountLedger> entSalesAccounts;
        List<CurrencyClass> entCurrencys;
        List<MasterValue> entAddorLess;
        List<Employee> entSalesMans;
        List<Agent> entAgents;
        List<Employee> entDoctors;
        List<MasterValue> entCountries;

        VoucherHDR entVoucherHdr;
        atLocalSettings localSett;
        UIHelper uiHelper;
        SqlHelper sqlHelper;
        bool onLoad = false;
        int iCurrencyID,iDefaultCash, iDefaultDepo;
        int iDefaultSalesAccount, iDefaultSalesType;
        string NumberFormat, sQtyFormat;
        decimal previousExRate;
        bool blnSanctioningRequired = false;
        List<MasterValue> entStateCodes;
        int iBillMultirate;
		string sKeyChar = "";
        bool blnOnMerging = false;
        SerializationHelper _serHelper;
        private bool blnBlockGrid = false;
        private bool blnBlockExceptRate = false;
        int? _iPackingHDRId, _iAgentID, _iPartyAccID;
        DataTable dtOldMappDTL;
        DataTable dtOldMappHDR;
        #endregion

        #region Constructor
        public SalesPackingView()
        {
            InitializeComponent();
            dgDetails.sGridID = "0DB40BE2-D94C-421A-BF09-879D09D3DF58";
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
            uiHelper = new UIHelper();
            sqlHelper = new SqlHelper();
            iContextID = (int)EnContextID.ANI_SalesPackingView ;
            bindSalesPackingProductDTL.AddingNew += new AddingNewEventHandler(bindSalesPackingProductDTL_AddingNew);
            localSett = new atLocalSettings();
            _serHelper = new SerializationHelper();
            ToolStripMenuItem mnuImport = new ToolStripMenuItem();
            mnuImport.BackColor = Color.White;
            mnuImport.Font = new Font("Open Sans", 10, FontStyle.Regular);
            mnuImport.Text = "Import";
            mnuImport.Image = Properties.Resources.Import;
            mnuImport.Click += new EventHandler(mnuImport_Click);
            ShareMenu.Items.Add(mnuImport);


            ToolStripMenuItem mnuExport = new ToolStripMenuItem();
            mnuExport.BackColor = Color.White;
            mnuExport.Font = new Font("Open Sans", 10, FontStyle.Regular);
            mnuExport.Text = "Export";
            mnuExport.Image = Properties.Resources.Export;
            mnuExport.Click += new EventHandler(mnuExport_Click);
            ShareMenu.Items.Add(mnuExport);

            ToolStripMenuItem mnuSendEmail = new ToolStripMenuItem();
            mnuSendEmail.BackColor = Color.White;
            mnuSendEmail.Font = new Font("Open Sans", 10, FontStyle.Regular);
            mnuSendEmail.Text = "Send Email";
            mnuSendEmail.Image = Properties.Resources.Mail;
            mnuSendEmail.Click += new EventHandler(mnuSendEmail_Click);
            ShareMenu.Items.Add(mnuSendEmail);

        }
        public SalesPackingView(int? iPackingHDRId, int? iAgentID, int? iPartyAccID):this()
        {
            _iPackingHDRId = iPackingHDRId;
            _iAgentID = iAgentID;
            _iPartyAccID = iPartyAccID;
        }
        void mnuExport_Click(object sender, EventArgs e)
        {
            Export();
        }
        void mnuImport_Click(object sender, EventArgs e)
        {
            Import();
        }
        void mnuSendEmail_Click(object sender, EventArgs e)
        {
            
            SendEmail();
            
        }
        void bindSalesPackingProductDTL_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgDetails.Rows.Count == bindSalesPackingProductDTL.Count)
            {
                bindSalesPackingProductDTL.RemoveAt(bindSalesPackingProductDTL.Count - 1);
            }

        }
        #endregion
        #region Public Properties
        public int SelectedVoucherID { get; set; }
        public string SelectedVoucherNo { get; set; }
        public decimal SelectedVoucherGrandTotal { get; set; }
        #endregion
        #region Public Methods
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.SalesPackingHDRs.OrderByDescending(x => x.id)
				.Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
				.Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
				.Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
			txtVoucherNo.Items.Clear();
			txtVoucherNo.DataSource = _Vouchers;
			if(_Vouchers.Count > 0) { txtVoucherNo.SelectedIndex = 0; }
			txtVoucherNo.Text = sTempVno;
		}
		public override void ReLoadData(string sVNo)
		{
			db = atContext.CreateContext();
            int _id = db.SalesPackingHDRs.Where(x => x.VoucherNo == sVNo
                && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID
                ).Select(x => x.id).FirstOrDefault();
			if(_id != 0)
			{
				ReLoadData(_id);
				onPopulate();
                AfterOnPopulate();
            }
			else
			{                
				string sEnteredVNO = txtVoucherNo.Text;
				NewClick();
				txtVoucherNo.Text = sEnteredVNO;
			}
		}
		public override void ReLoadData(int SalesPackingHDRID)
		{
			db = atContext.CreateContext();
			onLoad = true;
			entSalesPackingHDR = db.SalesPackingHDRs.Where(x => x.id == SalesPackingHDRID).SingleOrDefault();
			if(entSalesPackingHDR != null)
			{
                #region Add Inactive Accounts
                #region Party
                if (entCashorParty.Where(x => x.id == entSalesPackingHDR.FK_CashAccountID).ToList().Count == 0)
                {
                    AccountLedger _Party = new AccountLedger();
                    _Party = db.AccountLedgers.Where(x => x.id == entSalesPackingHDR.FK_CashAccountID).SingleOrDefault();
                    entCashorParty.Add(_Party);
                    objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
                }
                #endregion

                #endregion
				NewRecord = false;
				txtVoucherNo.Text = entSalesPackingHDR.VoucherNo;
				dtVoucherDate.Value = entSalesPackingHDR.VoucherDate.Value;

                cmbParty.SelectedValue = entSalesPackingHDR.FK_CashAccountID;
                cmbCountry.Text = entSalesPackingHDR.Country;
                cmbFreightMode.Text = entSalesPackingHDR.FreightMode;
                txtReferenceNo.Text = entSalesPackingHDR.ReferenceNo;
                btnAgainstInvoice.Text = entSalesPackingHDR.InvoiceNo;
                btnAgainstInvoice.Tag = entSalesPackingHDR.FK_SalesHDRID;

                if (entSalesPackingHDR.Cancelled.toBool())
				{
					lblStatus.Text = MessageKeys.MsgCancelledVoucher;
					lblStatus.Visible = true;
                    //SaveButton.Visible = EditButton.Visible = false;
				}
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                    //SaveButton.Visible = EditButton.Visible = true;
                }
				
				var CurrentDtl = (from pdtl in db.SalesPackingProductDTLs
								  join prd in db.Products on pdtl.FK_ProductID equals prd.id
								  where pdtl.FK_SalesPackingHDRID == entSalesPackingHDR.id
								  select new { pdtl, prd }).ToList();
				CurrentDtl.ForEach(x =>
				{
					x.pdtl.ProductCode = x.prd.Code;
					x.pdtl.ProductName = x.prd.Name;
                    
				});
				entSalesPackingProductDTLs = CurrentDtl.Select(x => x.pdtl).OrderBy(x => x.SlNo).ToList();
				entOldSalesPackingProductDTLs = new List<SalesPackingProductDTL>(entSalesPackingProductDTLs);
				entSalesPackingBoxDTLs = db.SalesPackingBoxDTLs.Where(x => x.FK_SalesPackingHDRID == entSalesPackingHDR.id).ToList();
				entOldSalesPackingBoxDTLs = new List<SalesPackingBoxDTL>(entSalesPackingBoxDTLs);
				
                
                BindProductGrid();
                BindBoxGrid();
				foreach(DataGridViewRow dvRow in dgDetails.Rows)
				{
					SalesPackingProductDTL objDTL = (SalesPackingProductDTL)dvRow.DataBoundItem;
					if(objDTL != null && objDTL.FK_ProductID != null)
					{
						LoadGridCombosRowWise(dvRow, objDTL.FK_ProductID.toInt32());                        
                    }
				}
				CalcNetTotal();

                LoadFullSerialNo();
                
                onLoad = false;
			}
		}
		#endregion
		#region Private Methods
		private void LoadProducts()
		{
			entProducts = db.Products.Where("1=2").ToList();
		}
		private void initEntities()
		{

			entParties = db.Parties
				.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
				.ToList()
				.OrderBy(x => x.Name).ToList();
            
			entCashorParty = aniHelper.GetCashorPartyEntity(db);
			
			entSalesPackingHDR = new SalesPackingHDR();
			
			entMultirates = db.MultiRates.OrderBy(x => x.id).ToList();
			MultiRate defaultMultirate = new MultiRate();
			defaultMultirate.RateName = GlobalFunctions.strDefaultCaption;
			defaultMultirate.id = 0;
			entMultirates.Add(defaultMultirate);

			List<int> masterTypes = GlobalFunctions.getListofAnalysisTypes();
			entAnalysisTypes = db.MasterTypes.Where(x => masterTypes.Contains(x.id)).OrderBy(x => x.Name).ToList();
			entAnalysisValues = db.MasterValues.Where(x => masterTypes.Contains((int)x.FK_MasterTypeID)).OrderBy(x => x.Name).ToList();
			entSalesPackingProductDTLs = db.SalesPackingProductDTLs.Where("1=2").ToList();
			entOldSalesPackingProductDTLs = new List<SalesPackingProductDTL>(entSalesPackingProductDTLs);
			entSalesPackingBoxDTLs = db.SalesPackingBoxDTLs.Where("1=2").ToList();
			entOldSalesPackingBoxDTLs = new List<SalesPackingBoxDTL>(entSalesPackingBoxDTLs);
			
			entUserType1 = new List<UserType1>();
			entUserType2 = new List<UserType2>();
			entUserType3 = new List<UserType3>();
			entUserType4 = new List<UserType4>();

            if (col_UserType1.Visible)
                GlobalFunctions.LoadProductUserTypes(1);
            if (col_UserType2.Visible)
                GlobalFunctions.LoadProductUserTypes(2);
            if (col_UserType3.Visible)
                GlobalFunctions.LoadProductUserTypes(3);
            if (col_UserType4.Visible)
                GlobalFunctions.LoadProductUserTypes(4);
        }
		private void PopulateCombos()
		{

			col_MultiRate.DataSource = entMultirates; col_MultiRate.DisplayMember = "RateName"; col_MultiRate.ValueMember = "id";

            objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");

            cmbFreightMode.DataSource = sqlHelper.FillData("select distinct FreightMode Name from TB_ANI_SalesPackingHDR");
            cmbFreightMode.DisplayMember = cmbFreightMode.ValueMember = "Name";

            cmbCountry.DataSource = sqlHelper.FillData("select distinct Country Name from TB_ANI_SalesPackingHDR");
            cmbCountry.DisplayMember = cmbCountry.ValueMember = "Name";
        }
        
        
		private void Clear()
		{
			try
			{
				entSalesPackingHDR = new SalesPackingHDR();

				lblTotalGrossWeight.Value = 0;
				lblTotalNetWeight.Value = 0;
                lblTotalQty.Value = 0;
                lblTotalBoxes.Value = 0;
				lblStatus.Visible = false;
                lblGrandTotal.Value = 0;

                blnOnMerging = false;
                btnAgainstInvoice.Tag = null;
                btnAgainstInvoice.Text = "Invoice";

                dtVoucherDate.Value = DateTime.Now;

				ApplyDefaultSettingstoCombos();

				ApplyLoginUserSettings();
                blnBlockGrid = false;
                blnBlockExceptRate = false;
                dtOldMappDTL = new DataTable();
                dtOldMappHDR = new DataTable();
            }
			catch(Exception ex)
			{
				throw ex;
			}
		}
		private void ApplyLoginUserSettings()
		{
			
			dtVoucherDate.Enabled = !GlobalFunctions.blnUsrDateLock;
			
			txtVoucherNo.Enabled = !GlobalFunctions.blnUsrLockVoucherNo;
            
		}
		private void GetSeqNo(string svno)
		{
            int iSalesTypeID = 0;
            int iDepoID = 0;
			txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.SalesPacking, iSalesTypeID, iDepoID, svno, GlobalFunctions.CurrentFiscalPeriodID);
        }
		private void CalcNetTotal()
        {
            if (entSalesPackingProductDTLs.Count > 0)
            {
                lblTotalBoxes.Value = entSalesPackingBoxDTLs.Count(x => (x.BoxNo ?? 0) != 0);                
                lblTotalGrossWeight.Value = entSalesPackingBoxDTLs.Sum(x => x.Weight).ToDecimal();
                lblTotalQty.Value = entSalesPackingProductDTLs.Sum(x => (x.Qty ?? 0) + (x.FreeQty ?? 0));
                lblTotalNetWeight.Value = entSalesPackingProductDTLs.Sum(x => x.Weight * (x.Qty ?? 0) + (x.FreeQty ?? 0)).ToDecimal();
            }
        }
        
        private void SelectProductDetails()
        {
			SalesPackingProductDTL salesDTL = (SalesPackingProductDTL)dgDetails.CurrentRow.DataBoundItem;
			if(salesDTL != null)
			{
                if (salesDTL.Qty == null)
                {
                    salesDTL.Qty = 1;
                    
                }
            }
        }
        private void SetLastBoxNo(SalesPackingProductDTL salesDTL)
        {
            if (dgDetails.CurrentRow.Index > 0)
            {
                SalesPackingProductDTL lastDtl = (SalesPackingProductDTL)dgDetails.Rows[dgDetails.CurrentRow.Index - 1].DataBoundItem;
                if (lastDtl != null && salesDTL.BoxNo == null)
                    salesDTL.BoxNo = lastDtl.BoxNo;
            }
        }
        
        private void RefreshProductInfo()
        {
            prdToolTip.initFields();
            SalesPackingProductDTL SalesPackingProductDTL = getCurrent();
            if (SalesPackingProductDTL != null)
            {
                int iDepoID = 0;
                prdToolTip.RefreshDetails(SalesPackingProductDTL.FK_ProductID.toInt32(), SalesPackingProductDTL.FK_BatchID, SalesPackingProductDTL.FK_UnitID, SalesPackingProductDTL.FK_RateID,
                    SalesPackingProductDTL.UserType1, SalesPackingProductDTL.UserType2, SalesPackingProductDTL.UserType3, SalesPackingProductDTL.UserType4, NumberFormat,ENMVMTTransactionType.Sales,iDepoID);
            }
        }
        
        
        private void CopyData(Object Pdtl, Object PreturnDtl)
        {
            Type sourceType = Pdtl.GetType();
            Type targetType = PreturnDtl.GetType();
            PropertyInfo[] srcProps = sourceType.GetProperties();
            foreach (PropertyInfo srcProp in srcProps)
            {
                PropertyInfo targetProperty = targetType.GetProperty(srcProp.Name);
                if (!isValidDataType(srcProp.PropertyType.ToString()))
                {
                    continue;
                }
                if (srcProp.Name == "id")
                {
                    continue;
                }
                if (!srcProp.CanRead)
                {
                    continue;
                }

                if (targetProperty == null)
                {
                    continue;
                }
                if (!targetProperty.CanWrite)
                {
                    continue;
                }
                if (targetProperty.GetSetMethod(true) != null && targetProperty.GetSetMethod(true).IsPrivate)
                {
                    continue;
                }
                if ((targetProperty.GetSetMethod().Attributes & MethodAttributes.Static) != 0)
                {
                    continue;
                }
                if (!targetProperty.PropertyType.IsAssignableFrom(srcProp.PropertyType))
                {
                    continue;
                }
                // Passed all tests, lets set the value
                try
                {

                    targetProperty.SetValue(PreturnDtl, srcProp.GetValue(Pdtl, null), null);
                }
                catch (Exception) { }
            }

        }
        private bool isValidDataType(string dataType)
        {
            bool isValid = false;
            switch (dataType)
            {
                case "System.Nullable`1[System.Double]":
                    isValid = true;
                    break;
                case "System.Nullable`1[System.Decimal]":
                    isValid = true;
                    break;
                case "System.Nullable`1[System.Int16]":
                    isValid = true;
                    break;
                case "System.Nullable`1[System.Int32]":
                    isValid = true;
                    break;
                case "System.Nullable`1[System.Int64]":
                    isValid = true;
                    break;
                case "System.Nullable`1[System.Boolean]":
                    isValid = true;
                    break;
                case "System.Nullable`1[System.DateTime]":
                    isValid = true;
                    break;
                case "System.Boolean":
                    isValid = true;
                    break;
                case "System.Int16":
                    isValid = true;
                    break;
                case "System.Int32":
                    isValid = true;
                    break;
                case "System.Int64":
                    isValid = true;
                    break;
                case "System.String":
                    isValid = true;
                    break;
                case "System.Decimal":
                    isValid = true;
                    break;
                case "System.Double":
                    isValid = true;
                    break;
            }
            return isValid;
        }
        
        private void LoadSettings()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType ==(int)ENMVMTTransactionType.SalesEstimation).Single().NoofDecimals.ToString2();
            sQtyFormat = "N" + GlobalFunctions.CompanyNoofDecimalsQty;
            

            
            lblTotalQty.Format = NumberFormat;            
            lblTotalBoxes.Format = NumberFormat;
            lblTotalGrossWeight.Format = NumberFormat;            
            lblTotalNetWeight.Format = NumberFormat;

            pnlProductDetails.Visible = GlobalFunctions.blnProductInfoToolTip;

            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = "Cancel"; }
            
            btnAnalysis.Enabled = GlobalFunctions.blnTransactionAnalysis;

        }
        private void LoadDefaultSettings()
        {
            Company company = db.Companies.Single();
            iCurrencyID= company.FK_Currency.toInt32();
            iDefaultCash = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultCash).Single().Value.toInt32();
            iDefaultDepo = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultDepo).Single().Value.toInt32();
            iDefaultSalesAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesAccount).Single().Value.toInt32();
            iDefaultSalesType = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesType).Single().Value.toInt32();
        }     
        private void ApplyDefaultSettingstoCombos()
        {
            cmbParty.SelectedValue = iDefaultCash;
        }
        
        
        

        private void AddToUserType1(string sUserType)
        {
            DataGridViewComboBoxCell _UserType1Cell = (dgDetails.CurrentRow.Cells[col_UserType1.Index] as DataGridViewComboBoxCell);
            entUserType1 = (List<UserType1>)_UserType1Cell.DataSource;
            if (!entUserType1.Any(x => x.Name == sUserType))
            {
                UserType1 ut1 = new UserType1();
                ut1.Name = sUserType;
                entUserType1.Add(ut1);
            }
        }
        private void AddToUserType2(string sUserType)
        {
            DataGridViewComboBoxCell _UserType2Cell = (dgDetails.CurrentRow.Cells[col_UserType2.Index] as DataGridViewComboBoxCell);
            entUserType2 = (List<UserType2>)_UserType2Cell.DataSource;
            if (!entUserType2.Any(x => x.Name == sUserType))
            {
                UserType2 ut2 = new UserType2();
                ut2.Name = sUserType;
                entUserType2.Add(ut2);
            }
        }
        private void AddToUserType3(string sUserType)
        {
            DataGridViewComboBoxCell _UserType3Cell = (dgDetails.CurrentRow.Cells[col_UserType3.Index] as DataGridViewComboBoxCell);
            entUserType3 = (List<UserType3>)_UserType3Cell.DataSource;
            if (!entUserType3.Any(x => x.Name == sUserType))
            {
                UserType3 ut3 = new UserType3();
                ut3.Name = sUserType;
                entUserType3.Add(ut3);
            }
        }
        private void AddToUserType4(string sUserType)
        {
            DataGridViewComboBoxCell _UserType4Cell = (dgDetails.CurrentRow.Cells[col_UserType4.Index] as DataGridViewComboBoxCell);
            entUserType4 = (List<UserType4>)_UserType4Cell.DataSource;
            if (!entUserType4.Any(x => x.Name == sUserType))
            {
                UserType4 ut4 = new UserType4();
                ut4.Name = sUserType;
                entUserType4.Add(ut4);
            }
        }           
        private void LoadBatches(DataGridViewRow _CurrentRow, int _ProductID)
        {
            entProductBatches = db.ProductBatches.Where(x => x.FK_ProductID == _ProductID).ToList();
            ProductBatch pbatch = new ProductBatch();
            pbatch.BatchCode = "";
            pbatch.id = 0;
            pbatch.BatchName = GlobalFunctions.strDefaultCaption;
            pbatch.FK_ProductID = _ProductID;
            entProductBatches.Add(pbatch);
            DataGridViewComboBoxCell _Batchcell = (_CurrentRow.Cells[col_Batch.Index] as DataGridViewComboBoxCell);
            _Batchcell.DataSource = entProductBatches; _Batchcell.DisplayMember = "BatchName"; _Batchcell.ValueMember = "id";
        }
        private void LoadUnits(DataGridViewRow _CurrentRow, int _ProductID)
        {
            entProductUnits = db.ProductUnits.Where(x => x.FK_ProductID == _ProductID).ToList();
            DataGridViewComboBoxCell _UnitCell = (_CurrentRow.Cells[col_Unit.Index] as DataGridViewComboBoxCell);
            _UnitCell.DataSource = entProductUnits; _UnitCell.DisplayMember = "Name"; _UnitCell.ValueMember = "id";
        }
        private void LoadUserType1(DataGridViewRow _CurrentRow, int _ProductID)
        {
            if (!dgDetails.Columns[col_UserType1.Name].Visible) return;

            entUserType1 = GlobalFunctions.GetProductUserType1(_ProductID);
            DataGridViewComboBoxCell _UserType1Cell = (_CurrentRow.Cells[col_UserType1.Index] as DataGridViewComboBoxCell);
            _UserType1Cell.DataSource = entUserType1; _UserType1Cell.DisplayMember = "Name"; _UserType1Cell.ValueMember = "Name";
        }
        private void LoadUserType2(DataGridViewRow _CurrentRow, int _ProductID)
        {
            if (!dgDetails.Columns[col_UserType2.Name].Visible) return;

            entUserType2 = GlobalFunctions.GetProductUserType2(_ProductID);
            DataGridViewComboBoxCell _UserType2Cell = (_CurrentRow.Cells[col_UserType2.Index] as DataGridViewComboBoxCell);
            _UserType2Cell.DataSource = entUserType2; _UserType2Cell.DisplayMember = "Name"; _UserType2Cell.ValueMember = "Name";
        }
        private void LoadUserType3(DataGridViewRow _CurrentRow, int _ProductID)
        {
            if (!dgDetails.Columns[col_UserType3.Name].Visible) return;

            entUserType3 = GlobalFunctions.GetProductUserType3(_ProductID);
            DataGridViewComboBoxCell _UserType3Cell = (_CurrentRow.Cells[col_UserType3.Index] as DataGridViewComboBoxCell);
            _UserType3Cell.DataSource = entUserType3; _UserType3Cell.DisplayMember = "Name"; _UserType3Cell.ValueMember = "Name";

        }
        private void LoadUserType4(DataGridViewRow _CurrentRow, int _ProductID)
        {
            if (!dgDetails.Columns[col_UserType4.Name].Visible) return;

            entUserType4 = GlobalFunctions.GetProductUserType4(_ProductID);
            DataGridViewComboBoxCell _UserType4Cell = (_CurrentRow.Cells[col_UserType4.Index] as DataGridViewComboBoxCell);
            _UserType4Cell.DataSource = entUserType4; _UserType4Cell.DisplayMember = "Name"; _UserType4Cell.ValueMember = "Name";
        }
        private void DeleteInvoice()
        {
            int hdrid = entSalesPackingHDR.id;
            SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.SalesPacking, entSalesPackingHDR.id);
            

            foreach (SalesPackingProductDTL SalesPackingProductDTL in entSalesPackingProductDTLs)
            {
                if (SalesPackingProductDTL.FK_ProductID != null)
                    db.SalesPackingProductDTLs.DeleteObject(SalesPackingProductDTL);
            }
            foreach (SalesPackingBoxDTL salesAdj in entSalesPackingBoxDTLs)
            {
                db.SalesPackingBoxDTLs.DeleteObject(salesAdj);
            }

            db.SalesPackingHDRs.DeleteObject(entSalesPackingHDR);
            db.SaveChanges();
        }
        private void CancelInvoice()
        {
            entSalesPackingHDR.Cancelled = true;
            
            db.ObjectStateManager.ChangeObjectState(entSalesPackingHDR, System.Data.EntityState.Modified);
            db.SaveChanges();
        }
        private void LoadGridCombosRowWise(DataGridViewRow _CurrentRow,int _ProductID)
        {
            LoadBatches(_CurrentRow, _ProductID);
            LoadUnits(_CurrentRow, _ProductID);
            LoadUserType1(_CurrentRow, _ProductID);
            LoadUserType2(_CurrentRow, _ProductID);
            LoadUserType3(_CurrentRow, _ProductID);
            LoadUserType4(_CurrentRow, _ProductID);
        }
        private void fillProductByCodeInCurrentRow()
        {
            int _productID = 0;
            string sCode = dgDetails.CurrentCell.Value.ToString();
            if (db.Products.Any(x => x.Code == sCode))
            {
                _productID = db.Products.Where(x => x.Code == textbox.Text).First().id;
                FillProductDetailsFromID(_productID);
                LoadGridCombosRowWise(dgDetails.CurrentRow, _productID);
            }
            else
            {
                dgDetails.CurrentCell.Value = "";
                if (dgDetails.CurrentRow.Cells[col_ProductID.Name].Value == null) { return; }
                _productID = dgDetails.CurrentRow.Cells[col_ProductID.Name].Value.ToString().ToInt32();
                FillProductDetailsFromID(_productID);
            }
        }
        
        
        private void SalesHDRDataAssigning()
        {
            entSalesPackingHDR.ContextID = iContextID;
            entSalesPackingHDR.LocationID = GlobalFunctions.LoginLocationID;
            entSalesPackingHDR.LoginUserID = GlobalFunctions.LoginUserID;
            entSalesPackingHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
            entSalesPackingHDR.VoucherNo = txtVoucherNo.Text;
            entSalesPackingHDR.VoucherDate = dtVoucherDate.Value;
            
            entSalesPackingHDR.FK_CashAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
            entSalesPackingHDR.FreightMode = cmbFreightMode.Text;
            entSalesPackingHDR.Country = cmbCountry.Text;
            entSalesPackingHDR.ReferenceNo = txtReferenceNo.Text;

        }
        public void Export()
        {
            SaveFileDialog svDlg = new SaveFileDialog();
            svDlg.Filter = "Sales Packing files (*.ses)|*.ses";
            if (svDlg.ShowDialog() == DialogResult.OK)
            {
                if (entSalesPackingProductDTLs != null && entSalesPackingProductDTLs.Where(x => x.FK_ProductID != null).ToList().Count > 0)
                {
                    //SalesPackingSerialize _salesSerialize = new SalesPackingSerialize();
                    //SalesHDRDataAssigning();
                    //_salesSerialize.entSalesPackingHDR = entSalesPackingHDR;
                    //_salesSerialize.entSalesPackingProductDTLs = entSalesPackingProductDTLs;
                    //_salesSerialize.entSalesPackingBoxDTLs = entSalesPackingBoxDTLs;
                    //_salesSerialize.entSalesPackingAnalysisDTLs = entSalesPackingAnalysisDTLs;
                    //_salesSerialize.VoucherNo = txtVoucherNo.Text;
                    //_salesSerialize.VoucherDate = dtVoucherDate.Value;
                    //_salesSerialize.Party = cmbParty.Text;
                    //_serHelper.ExportSalesPacking(_salesSerialize, svDlg.FileName);
                }
            }
        }
        public void Import()
        {
            OpenFileDialog opnDlg = new OpenFileDialog();
            opnDlg.Filter = "Sales Packing files (*.ses)|*.ses";
            if (opnDlg.ShowDialog() == DialogResult.OK)
            {
                //SalesPackingSerialize _salesSerialize = new SalesPackingSerialize();
                //_salesSerialize = _serHelper.ImportSalesPacking(opnDlg.FileName);
                //if (_salesSerialize != null)
                //{
                //    entSalesPackingHDR = _salesSerialize.entSalesPackingHDR;
                //    entSalesPackingProductDTLs = _salesSerialize.entSalesPackingProductDTLs;
                //    entSalesPackingBoxDTLs = _salesSerialize.entSalesPackingBoxDTLs;
                //    entSalesPackingAnalysisDTLs = _salesSerialize.entSalesPackingAnalysisDTLs;
                //    entSalesPackingHDR.id = 0;
                //    foreach (SalesPackingProductDTL dtl in entSalesPackingProductDTLs)
                //    {
                //        dtl.id = 0;
                //        dtl.FK_SalesPackingHDRID = 0;
                //    }
                //    foreach (SalesPackingBoxDTL dtl in entSalesPackingBoxDTLs)
                //    {
                //        dtl.id = 0;
                //        dtl.FK_SalesPackingHDRID = 0;
                //    }
                //    foreach (SalesPackingAnalysisDTL dtl in entSalesPackingAnalysisDTLs)
                //    {
                //        dtl.id = 0;
                //        dtl.FK_SalesPackingHDRID = 0;
                //    }
                //    BindProductGrid();
                //    foreach (DataGridViewRow dvRow in dgDetails.Rows)
                //    {
                //        SalesPackingProductDTL objDTL = (SalesPackingProductDTL)dvRow.DataBoundItem;
                //        if (objDTL != null && objDTL.FK_ProductID != null)
                //        {
                //            LoadGridCombosRowWise(dvRow, objDTL.FK_ProductID.toInt32());
                //        }
                //    }
                //}
            }
        }
        
        private void fillMultiRate()
        {
            if (iBillMultirate == 0) { return; }
            if (entSalesPackingProductDTLs.Count > 0)
            {
                if (atMessageBox.Show("Do You Want to Change Multirate of All items?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }
            }
            foreach (SalesPackingProductDTL salesDtl in entSalesPackingProductDTLs)
            {
                salesDtl.FK_RateID = iBillMultirate;
                salesDtl.Rate = aniHelper.SelectRateFromProduct(salesDtl, db, ENMVMTTransactionType.Sales, (cmbParty.SelectedValue == null ? 0 : cmbParty.SelectedValue.ToInt32()));
            }
        }
		private bool IsNewComboItemAllowed(DataGridViewColumn col)
		{
			return col.Name != col_MultiRate.Name && col.Name != col_Unit.Name;
		}
        private void ShowStockMonitor()
        {
            try
            {
                IInventoryDTL _sales = (IInventoryDTL)getCurrent();
                if (_sales == null) { return; }
                int iProductID = _sales.FK_ProductID.toInt32();
                StockMonitorView _stockMonitor = new StockMonitorView(iProductID);
                _stockMonitor.ShowDialog();
            }
            catch (Exception ex)
            {
				ExceptionManager.Process(ex);
            }
        }
        private void SendEmail()
        {
            this.Cursor = Cursors.WaitCursor;
            try
            {
                if (cmbParty.SelectedValue == null)
                {
                    errProvider.SetError(cmbParty, "Party Must be selected!");
                    this.Cursor = Cursors.Arrow;
                    return;
                }
                if (entSalesPackingProductDTLs != null && entSalesPackingProductDTLs.Where(x => x.FK_ProductID != null).ToList().Count > 0)
                {
                    string sTo = "";
                    int iAccountID = cmbParty.SelectedValue.ToString().ToInt32();
                    Party _party = db.Parties.Where(x => x.FK_Account == iAccountID).FirstOrDefault();
                    if (_party != null)
                    {
                        PartyDTL _partyDtl = db.PartyDTLs.Where(x => x.FK_PartyID == _party.id).FirstOrDefault();
                        if (_partyDtl != null)
                        {
                            sTo = _partyDtl.Email;
                        }
                    }
                    else
                    {
                        Supplier _supplier = db.Suppliers.Where(x => x.FK_Account == iAccountID).FirstOrDefault();
                        if (_supplier != null)
                        {
                            SupplierDTL supplierDtl = db.SupplierDTLs.Where(x => x.FK_SupplierID == _supplier.id).SingleOrDefault();
                            if (supplierDtl != null)
                            {
                                sTo = supplierDtl.Email;
                            }
                        }
                    }
                    if (sTo.Trim() == "")
                    {
                        MessageBox.Show("Email address of party or supplier must be set!");
                        this.Cursor = Cursors.Arrow;
                        return;
                    }
                    string sPath = Application.StartupPath + "\\Temp\\SalesPacking_" + txtVoucherNo.Text + ".ses";
                    string sExportPath = Application.StartupPath + "\\Temp\\SalesPacking_" + txtVoucherNo.Text + ".pdf";
                    //SalesPackingSerialize _salesSerialize = new SalesPackingSerialize();
                    //SalesHDRDataAssigning();
                    //_salesSerialize.entSalesPackingHDR = entSalesPackingHDR;
                    //_salesSerialize.entSalesPackingProductDTLs = entSalesPackingProductDTLs;
                    //_salesSerialize.entSalesPackingBoxDTLs = entSalesPackingBoxDTLs;
                    //_salesSerialize.entSalesPackingAnalysisDTLs = entSalesPackingAnalysisDTLs;
                    //_salesSerialize.VoucherNo = txtVoucherNo.Text;
                    //_salesSerialize.VoucherDate = dtVoucherDate.Value;
                    //_salesSerialize.Party = cmbParty.Text;
                    //_serHelper.ExportSalesPacking(_salesSerialize, sPath);
                    //string sBody = "";
                    //MailHelper _mailHelper = new MailHelper();
                    //_mailHelper.sTo = sTo;
                    //_mailHelper.sSubject = "Sales Packing Voucher No: " + txtVoucherNo.Text;

                    //sBody = atLocalSettings.Default.SalesEmailTemplate;
                    //sBody = sBody.Replace("@VoucherNo", txtVoucherNo.Text)
                    //.Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                    //.Replace("@CompanyAddress", GlobalFunctions.sCompanyAddress)
                    //.Replace("@CompanyName", GlobalFunctions.sCompanyName)
                    //.Replace("@CompanyEmail", GlobalFunctions.sCompanyEmail)
                    //.Replace("@CompanyMobile", GlobalFunctions.sCompanyMobile)
                    //.Replace("@VoucherNo", txtVoucherNo.Text)
                    //.Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                    //.Replace("@GrandTotal", lblGrandTotal.Value.ToString(NumberFormat));

                    //_mailHelper.sBody = sBody;
                    //if (GlobalFunctions.blnConfirmationForEmail)
                    //{
                    //    EmailConfirmationView emailConfirm = new EmailConfirmationView(_mailHelper.sSubject, _mailHelper.sBody);
                    //    if (emailConfirm.ShowDialog() == DialogResult.OK)
                    //    {
                    //        _mailHelper.sSubject = emailConfirm.sSubject;
                    //        _mailHelper.sBody = emailConfirm.sBody;
                    //    }
                    //    this.Cursor = Cursors.WaitCursor;
                    //}
                   
                    //if (File.Exists(sPath))
                    //{
                    //    _mailHelper.entAttachments.Add(new Attachment(sPath));
                    //}
                    //if (entSalesPackingHDR.id != 0)
                    //{
                    //    if (File.Exists(sExportPath))
                    //    {
                    //        File.Delete(sExportPath);
                    //    }
                    //    PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
                    //    printInvoice.PrintOut(MessageKeys.MsgSalesPacking, entSalesPackingHDR.id, cmbSalesType.SelectedValue.ToString().ToInt32(), true, sExportPath);
                    //    if (File.Exists(sExportPath))
                    //    {
                    //        _mailHelper.entAttachments.Add(new Attachment(sExportPath));
                    //    }
                    //}
                    //_mailHelper.SendEmail();
                    //if (File.Exists(sExportPath))
                    //{
                    //    File.Delete(sExportPath);
                    //}
                    //if (File.Exists(sPath))
                    //{
                    //    File.Delete(sPath);
                    //}
                    //MessageBox.Show("Sending mail succeeded");

                }
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
                this.Cursor = Cursors.Arrow;
            }
        }
        #endregion
        #region GridMethods
        private void LoadCurrentSerialNo()
        {
                if (dgDetails.CurrentRow == null) { return; }
                if (!bindSalesPackingProductDTL.AllowNew) { return; }
                dgDetails.CurrentRow.Cells[col_slno.Name].Value = dgDetails.CurrentRow.Cells[col_slno.Name].RowIndex+1;
               
        }
        private void LoadFullSerialNo()
        {
            int i = 1;
            foreach (DataGridViewRow row in dgDetails.Rows)
            {
                row.Cells[col_slno.Name].Value = i;
                i = i + 1;
            }

        }
        private SalesPackingProductDTL getCurrent()
        {
            try
            {

                if (dgDetails.CurrentRow != null)
                {
                    SalesPackingProductDTL SalesPackingProductDTL = (SalesPackingProductDTL)dgDetails.CurrentRow.DataBoundItem;
                    return SalesPackingProductDTL;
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
        private void BindProductGrid()
        {
            try
            {
                dgDetails.AutoGenerateColumns = false;
                dgDetails.EndEdit();
                bindSalesPackingProductDTL.DataSource = null;
                bindSalesPackingProductDTL.DataSource = entSalesPackingProductDTLs;
                dgDetails.DataSource = bindSalesPackingProductDTL;
            }
            catch (Exception)
            {

                throw;
            }
        }
        private void BindBoxGrid()
        {
            try
            {
                dgBoxes.AutoGenerateColumns = false;
                dgBoxes.EndEdit();
                bindSalesPackingBoxDTL.DataSource = null;
                bindSalesPackingBoxDTL.DataSource = entSalesPackingBoxDTLs;
                dgBoxes.DataSource = bindSalesPackingBoxDTL;
                dgBoxes.CurrentCell = null;
            }
            catch (Exception)
            {

                throw;
            }
        }
        private void initGridColumns()
        {
            try
            {
                col_UserType1.HeaderText = Common.GlobalFunctions.UserType1Caption;
                col_UserType2.HeaderText = Common.GlobalFunctions.UserType2Caption;
                col_UserType3.HeaderText = Common.GlobalFunctions.UserType3Caption;
                col_UserType4.HeaderText = Common.GlobalFunctions.UserType4Caption;
                col_Batch.Visible = GlobalFunctions.blnBatch;
                col_Unit.Visible = GlobalFunctions.blnUnit;
                col_MultiRate.Visible = GlobalFunctions.blnMultiRate;
                col_UserType1.Visible = GlobalFunctions.blnUserType1;
                col_UserType2.Visible = GlobalFunctions.blnUserType2;
                col_UserType3.Visible = GlobalFunctions.blnUserType3;
                col_UserType4.Visible = GlobalFunctions.blnUserType4;
                col_ItemNote.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.ItemNote);
				col_FreeQty.Visible = GlobalFunctions.blnFreeIssues;
                entSalesPackingProductDTLs = db.SalesPackingProductDTLs.Where("1=2").ToList();
                
                col_BCode.Visible = GlobalFunctions.blnRateWiseBarcodeReading;

                
            }
            catch (Exception)
            {

                throw;
            }
        }
        private void ApplyGridStyles()
        {
            try
            {
                col_BCode.DefaultCellStyle.Format = GlobalFunctions.getANIVariable("BarcodeFormat");
                col_Qty.DefaultCellStyle.Format =  sQtyFormat;
                col_FreeQty.DefaultCellStyle.Format = sQtyFormat;
                col_box_Lenght.DefaultCellStyle.Format = sQtyFormat;
                col_box_Width.DefaultCellStyle.Format = sQtyFormat;
                col_box_Height.DefaultCellStyle.Format = sQtyFormat;
                col_Weight.DefaultCellStyle.Format = NumberFormat;
                col_box_Weight.DefaultCellStyle.Format = NumberFormat;

                lblTotalQty.Format = sQtyFormat;
                lblTotalBoxes.Format = sQtyFormat;
                lblTotalGrossWeight.Format = NumberFormat;
                lblTotalNetWeight.Format = NumberFormat;
                lblGrandTotal.Format = NumberFormat;

                
            }
            catch (Exception)
            {

                throw;
            }

        }
        private void ShowNewBatch(string BatchName)
        {
            SalesPackingProductDTL SalesPackingProductDTL = getCurrent();
            if (SalesPackingProductDTL != null)
            {
                int iProductID = SalesPackingProductDTL.FK_ProductID.toInt32();
                if (entProductBatches.Where(x => x.FK_ProductID == iProductID && x.BatchName == BatchName).ToList().Count > 0)
                {
                    return;
                }
                int iBatchID;
                NewBatchView frmBatch = new NewBatchView(iContextID, SalesPackingProductDTL.FK_ProductID.toInt32(), BatchName);
                if (frmBatch.ShowDialog() == DialogResult.OK)
                {
                    iBatchID = frmBatch.BatchID;
                    ProductBatch pbatch = db.ProductBatches.Where(x => x.id == iBatchID).SingleOrDefault();
                    entProductBatches.Add(pbatch);
                    dgDetails.CurrentCell.Value = iBatchID;
                }
            }
        }
        private void EditBatch(int BatchID)
        {
            SalesPackingProductDTL SalesPackingProductDTL = getCurrent();
            if (SalesPackingProductDTL != null)
            {
                int iProductID = SalesPackingProductDTL.FK_ProductID.toInt32();
                if (entProductBatches.Where(x => x.id == BatchID).ToList().Count > 0)
                {
                    NewBatchView frmBatch = new NewBatchView(iContextID, SalesPackingProductDTL.FK_ProductID.toInt32(), BatchID);
                    if (frmBatch.ShowDialog() == DialogResult.OK)
                    {
                        dgDetails.CurrentCell.Value = BatchID;
                    }
                }
            }
        }
		private void FillProductDetailsFromID(int iProductID)
        {
			SalesPackingProductDTL salesDtl = getCurrent();
			if(salesDtl != null)
            {
                if (iBillMultirate != 0)
                {
                    salesDtl.FK_RateID = iBillMultirate;
                }
				aniHelper.FillProductDetailsFromID(iProductID, salesDtl, db, ENMVMTTransactionType.Sales, (cmbParty.SelectedValue == null ? 0 : cmbParty.SelectedValue.ToInt32()));
				dgDetails.CurrentCell = MoveForward(dgDetails.CurrentCell);
                ProductVRL pv = db.ProductVRLs.FirstOrDefault(x => x.FK_ProductID == iProductID);
                salesDtl.Weight = pv.Weight;
                SetLastBoxNo(salesDtl);
            }
        }
        private DataGridViewCell MoveForward(DataGridViewCell _currentCell)
        {
            int row_index = _currentCell.OwningRow.Index;
            int col_index = _currentCell.OwningColumn.Index;
            DataGridViewCell cell = dgDetails.Rows[row_index].Cells[col_index + 1];
            if (cell.Visible && cell.ReadOnly == false)
            {
                return cell;
            }
            else
            {
               return  MoveForward(cell);
            }
        }
        private DataGridViewRow GetProductAlreadyExistRow(int _ProductID, DataGridViewRow currentRow)
        {
            DataGridViewRow drowProductExist = null;
            foreach (DataGridViewRow drow in dgDetails.Rows)
            {
                if (drow != null && drow.DataBoundItem != null && drow != currentRow)
                {
                    IInventoryDTL _invDtl = (IInventoryDTL)drow.DataBoundItem;
                    ProductUnit punit = null;
                    if (_invDtl != null)
                    {
                        punit = db.ProductUnits.Where(x => x.FK_ProductID == _ProductID
                            && x.isBaseUnit == 1
                            ).SingleOrDefault();
                    }
                    if (_invDtl.FK_ProductID == _ProductID && (_invDtl.FK_UnitID == null
                        || (punit != null && _invDtl.FK_UnitID == punit.id)
                        )
                        )
                    {
                        drowProductExist = drow;
                        break;
                    }
                }
            }
            return drowProductExist;
        }
        private DataGridViewRow GetUnitBarcodeAlreadyExistRow(string sunitBarcode, DataGridViewRow currentRow)
        {
            DataGridViewRow drowUnitBarcodeExist = null;
            ProductRates prateUnit = db.ProductRates.Where(x => x.UnitBarcode == sunitBarcode && x.isDefault == true).FirstOrDefault();
            if (prateUnit == null) { return null; }
            foreach (DataGridViewRow drow in dgDetails.Rows)
            {
                if (drow != null && drow.DataBoundItem != null && drow != currentRow)
                {
                    IInventoryDTL _invDtl = (IInventoryDTL)drow.DataBoundItem;
                    if (_invDtl.FK_UnitID == prateUnit.FK_UnitID && _invDtl.FK_ProductID == prateUnit.FK_ProductID)
                    {
                        drowUnitBarcodeExist = drow;
                        break;
                    }
                }
            }
            return drowUnitBarcodeExist;
        }
        private DataGridViewRow GetBatchBarcodeAlreadyExistRow(string sBatchBarcode, DataGridViewRow currentRow)
        {
            DataGridViewRow drowBatchBarcodeExist = null;
            ProductRates prateBatch = db.ProductRates.Where(x => x.BatchBarcode == sBatchBarcode).FirstOrDefault();
            if (prateBatch == null) { return null; }
            foreach (DataGridViewRow drow in dgDetails.Rows)
            {
                if (drow != null && drow.DataBoundItem != null && drow != currentRow)
                {
                    IInventoryDTL _invDtl = (IInventoryDTL)drow.DataBoundItem;
                    if (_invDtl.FK_BatchID == prateBatch.FK_BatchID && _invDtl.FK_ProductID == prateBatch.FK_ProductID)
                    {
                        drowBatchBarcodeExist = drow;
                        break;
                    }
                }
            }
            return drowBatchBarcodeExist;
        }
        private DataGridViewRow GetProductRateBarcodeAlreadyExistRow(int iBarcode, DataGridViewRow currentRow)
        {
            DataGridViewRow droPrateBarcodeExist = null;
            ProductRates prate = db.ProductRates.Where(x => x.id == iBarcode).FirstOrDefault();
            if (prate == null) { return null; }
            foreach (DataGridViewRow drow in dgDetails.Rows)
            {
                if (drow != null && drow.DataBoundItem != null && drow != currentRow)
                {
                    IInventoryDTL _invDtl = (IInventoryDTL)drow.DataBoundItem;
                    if (_invDtl.iBarcode == iBarcode)
                    {
                        droPrateBarcodeExist = drow;
                        break;
                    }
                }
            }
            return droPrateBarcodeExist;
        }
        private bool FillBarcodeDetails(string sBarcodeID)
        {
            int iBarcodeID = sBarcodeID.ToInt32();
            BarcodeHelper _barcodeHelper = new BarcodeHelper();
            int iWeProductID;
            int? iSerialProductID;
            string serialString;
            ANICommon.ClearProductDetails(getCurrent());
            if (db.ProductRates.Any(x => x.id == iBarcodeID) && GlobalFunctions.blnUsingBarcodeSales && (GlobalFunctions.blnRateWiseBarcodeReading || GlobalFunctions.blnBatchSelection))
            {
                SalesPackingProductDTL salesDtl = getCurrent();
                if (salesDtl == null) { return false; }
                int _SelectedProduct;
                DataGridViewRow drPrateBarcodeExist = GetProductRateBarcodeAlreadyExistRow(iBarcodeID, dgDetails.CurrentRow);
                if (drPrateBarcodeExist != null)
                {
                    IInventoryDTL _invDtl = (IInventoryDTL)drPrateBarcodeExist.DataBoundItem;
                    _invDtl.Qty = _invDtl.Qty + 1;
                    dgDetails.Refresh();
                    blnOnMerging = true;
                    textbox.Text = "";
                    return true;
                }
                ProductRates prate = db.ProductRates.Where(x => x.id == iBarcodeID).Single();
                Product p = db.Products.Where(x => x.id == prate.FK_ProductID).Single();
                _SelectedProduct = prate.FK_ProductID.toInt32();
                salesDtl.ProductCode = p.Code;
                salesDtl.ProductName = p.Name;
                //  purchaseDtl.FK_ProductRateID = prate.id;
                salesDtl.FK_ProductID = prate.FK_ProductID;
                salesDtl.FK_BatchID = prate.FK_BatchID;
                salesDtl.FK_RateID = prate.FK_RateID;
                salesDtl.FK_UnitID = prate.FK_UnitID;
                salesDtl.UserType1 = prate.UserType1;
                salesDtl.UserType2 = prate.UserType2;
                salesDtl.UserType3 = prate.UserType3;
                salesDtl.UserType4 = prate.UserType4;
                salesDtl.Qty = 1;

                SetLastBoxNo(salesDtl);
                salesDtl.iBarcode = iBarcodeID;
                LoadGridCombosRowWise(dgDetails.CurrentRow, _SelectedProduct);
                CalcNetTotal();
                return true;
            }
            else if (db.Products.Where(x => x.Code == sBarcodeID).Any()) // Product Based Code
            {
                Product product = db.Products.Where(x => x.Code == sBarcodeID).FirstOrDefault();
                DataGridViewRow drProductExist = GetProductAlreadyExistRow(product.id, dgDetails.CurrentRow);
                if (drProductExist != null && GlobalFunctions.blnUsingBarcodeSales)
                {
                    IInventoryDTL _invDtl = (IInventoryDTL)drProductExist.DataBoundItem;
                    _invDtl.Qty = _invDtl.Qty + 1;
                    dgDetails.Refresh();
                    CalcNetTotal();
                    blnOnMerging = true;
                    textbox.Text = "";
                    return true;
                }
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = product.id;
                int _productID = dgDetails.CurrentRow.Cells[col_ProductID.Name].Value.ToString().ToInt32();
                FillProductDetailsFromID(_productID);
                LoadGridCombosRowWise(dgDetails.CurrentRow, _productID);
                CalcNetTotal();
                return true;
            }
            else if (db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID && x.isDefault == true).Any() && GlobalFunctions.blnUsingBarcodeSales) // Unit Based Barcode
            {
                DataGridViewRow dUnitBarcodeExist = GetUnitBarcodeAlreadyExistRow(sBarcodeID, dgDetails.CurrentRow);
                if (dUnitBarcodeExist != null)
                {
                    IInventoryDTL _invDtl = (IInventoryDTL)dUnitBarcodeExist.DataBoundItem;
                    _invDtl.Qty = _invDtl.Qty + 1;
                    dgDetails.Refresh();
                    CalcNetTotal();
                    blnOnMerging = true;
                    textbox.Text = "";
                    return true;
                }
                ProductRates prateUnit = db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID && x.isDefault == true).FirstOrDefault();
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = prateUnit.FK_ProductID;
                dgDetails.CurrentRow.Cells[col_Unit.Name].Value = prateUnit.FK_UnitID;
                FillProductDetailsFromID(prateUnit.FK_ProductID.toInt32());
                //dgDetails.CurrentRow.Cells[col_Rate.Name].Value = prateUnit.SalesRate / txtExRate.Value2;
	
                LoadGridCombosRowWise(dgDetails.CurrentRow, prateUnit.FK_ProductID.ToInt32());
                CalcNetTotal();
                return true;
            }
            else if (db.ProductRates.Where(x => x.BatchBarcode == sBarcodeID).Any() && GlobalFunctions.blnUsingBarcodeSales) // Batch Barcode
            {
                DataGridViewRow dBatchBarcodeExist = GetBatchBarcodeAlreadyExistRow(sBarcodeID, dgDetails.CurrentRow);
                if (dBatchBarcodeExist != null)
                {
                    IInventoryDTL _invDtl = (IInventoryDTL)dBatchBarcodeExist.DataBoundItem;
                    _invDtl.Qty = _invDtl.Qty + 1;
                    dgDetails.Refresh();
                    CalcNetTotal();
                    blnOnMerging = true;
                    textbox.Text = "";
                    return true;
                }
                ProductRates prateBatch = db.ProductRates.Where(x => x.BatchBarcode == sBarcodeID).FirstOrDefault();
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = prateBatch.FK_ProductID;
                FillProductDetailsFromID(prateBatch.FK_ProductID.toInt32());
                dgDetails.CurrentRow.Cells[col_Batch.Name].Value = prateBatch.FK_BatchID;
                LoadGridCombosRowWise(dgDetails.CurrentRow, prateBatch.FK_ProductID.ToInt32());
                CalcNetTotal();
                return true;
            }
            else if (_barcodeHelper.isInternationalBarcode(ref db, sBarcodeID, out iWeProductID))
            {
                DataGridViewRow drProductExist = GetProductAlreadyExistRow(iWeProductID, dgDetails.CurrentRow);
                if (drProductExist != null)
                {
                    IInventoryDTL _invDtl = (IInventoryDTL)drProductExist.DataBoundItem;
                    _invDtl.Qty = _invDtl.Qty + 1;
                    dgDetails.Refresh();
                    CalcNetTotal();
                    blnOnMerging = true;
                    textbox.Text = "";
                    return true;
                }
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = iWeProductID;
                FillProductDetailsFromID(iWeProductID);
                LoadGridCombosRowWise(dgDetails.CurrentRow, iWeProductID);
                CalcNetTotal();
                return true;
            }
            else if (SerialHelper.isSerialNoBarcode(sBarcodeID, ENMVMTTransactionType.SalesPacking, out serialString, out iSerialProductID))
            {
                dgDetails.CurrentRow.Cells[col_ProductID.Name].Value = iSerialProductID.ToInt32();
                FillProductDetailsFromID(iSerialProductID.ToInt32());
                LoadGridCombosRowWise(dgDetails.CurrentRow, iSerialProductID.ToInt32());
                IInventoryDTL2 _invDtl = (IInventoryDTL2)dgDetails.CurrentRow.DataBoundItem;
                if (_invDtl != null)
                {
                    _invDtl.SerialNumbers = serialString;
                }
                CalcNetTotal();
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion
        #region Form Events
        private void PurchaseInvoiceView_atInitialise()
        {
            try
            {
                entAdjustmentAccounts = db.AccountLedgers
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .OrderBy(x=>x.LedgerName).ToList();
                entAddorLess = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.AddorLess).ToList();
                LoadProducts();
                initEntities();
                initGridColumns();
                ApplyGridStyles();
                PopulateCombos();
                LoadSettings();
                LoadDefaultSettings();
                GetSeqNo("");
                this.Text = "Sales Packing";
				dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
                dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
                ShareButton.Visible = true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.Initialise);                
            }
        }
        private void PurchaseInvoiceView_atNewClick(object source)
        {
            try
            {
                initEntities();
                initGridColumns();
                ApplyGridStyles();
                PopulateCombos();
                BindProductGrid();
                BindBoxGrid();
                Clear();
                GetSeqNo("");
                cmbParty.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.New);
            }
        }
        private void PurchaseInvoiceView_atAfterInitialise()
        {
            NewClick();
        }
        private bool PurchaseInvoiceView_atPrint(object source)
        {
            
            if (entSalesPackingHDR.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Sales Packing", entSalesPackingHDR.id, 0, GlobalFunctions.blnPrintPreview);
            return true;
        }

        private bool PurchaseInvoiceView_atValidate(object source)
        {
            try
            {
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    errProvider.RightToLeft = true;
                }
                if (txtVoucherNo.Text.Trim() == "") { errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeSelected.GetMsg()); txtVoucherNo.Focus(); return false; }                
                if (entSalesPackingProductDTLs.Where(x => x.FK_ProductID != null).ToList().Count <= 0) { errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); dgDetails.Focus(); return false; }
                if (cmbParty.SelectedValue == null) { errProvider.SetError(cmbParty, MessageKeys.MsgCashorPartyMustBeSelected); cmbParty.Focus(); return false; }
                foreach (DataGridViewRow drow in dgDetails.Rows)
                {
                    SalesPackingProductDTL SalesPackingProductDTL = (SalesPackingProductDTL)drow.DataBoundItem;
                    if (SalesPackingProductDTL != null && SalesPackingProductDTL.FK_ProductID != null)
                    {                        
                        if (SalesPackingProductDTL.Qty == null)
                        { 
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false; 
                        }
                        if ((SalesPackingProductDTL.Qty.ToDecimal() + SalesPackingProductDTL.FreeQty.ToDecimal()) == 0)
                        {
                            drow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                            dgDetails.CurrentCell = drow.Cells[col_Qty.Name];
                            return false;
                        }
                        
                    }
                }
                return true;
            }
            catch (IndexOutOfRangeException)
            {
                return false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.Validate);                
                return false;
            }
        }
        private bool PurchaseInvoiceView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    db = atContext.CreateContext();
                    GetSeqNo(txtVoucherNo.Text);
                }

                #region Saving Sales Order  Hdr Entity
                SalesHDRDataAssigning();

                if (NewRecord)
                {
                    db.SalesPackingHDRs.AddObject(entSalesPackingHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entSalesPackingHDR, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted Grid Items
                var a1 = entOldSalesPackingProductDTLs.Select(x => new { id = x.id });
                var a2 = entSalesPackingProductDTLs.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    SalesPackingProductDTL delItem = entOldSalesPackingProductDTLs.Where(x => x.id == deletedItem.id).First();
                    db.SalesPackingProductDTLs.DeleteObject(delItem);
                    entSalesPackingProductDTLs.Remove(delItem);
                }
                #endregion
                #region Removing Grid Items of Box
                var ad1 = entOldSalesPackingBoxDTLs.Select(x => new { id = x.id });
                var ad2 = entSalesPackingBoxDTLs.Select(y => new { id = y.id });
                var adjdeletedItems = ad1.Except(ad2);
                foreach (var addeletedItem in adjdeletedItems)
                {
                    SalesPackingBoxDTL addelItem = entOldSalesPackingBoxDTLs.Where(x => x.id == addeletedItem.id).First();
                    db.SalesPackingBoxDTLs.DeleteObject(addelItem);
                    entSalesPackingBoxDTLs.Remove(addelItem);
                }
                #endregion
                
                #region Adding or Updating of Box
                foreach (SalesPackingBoxDTL adjustmentDtl in entSalesPackingBoxDTLs)
                {
                        adjustmentDtl.FK_SalesPackingHDRID = entSalesPackingHDR.id;
                        adjustmentDtl.ContextID = iContextID;
                        adjustmentDtl.LocationID = GlobalFunctions.LoginLocationID;
                        adjustmentDtl.LoginUserID = GlobalFunctions.LoginUserID;
                        if (db.SalesPackingBoxDTLs.Where(x => x.id == adjustmentDtl.id).ToList().Count == 0)
                        {
                            db.SalesPackingBoxDTLs.AddObject(adjustmentDtl);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(adjustmentDtl, System.Data.EntityState.Modified);
                        }
                }
                #endregion
                
                #region Adding or Updating SalesPackingProductDTLs
                foreach (SalesPackingProductDTL SalesPackingProductDTL in bindSalesPackingProductDTL.List)
                {
                    if (SalesPackingProductDTL.FK_ProductID != null)
                    {
                        SalesPackingProductDTL.FK_SalesPackingHDRID = entSalesPackingHDR.id;
                        SalesPackingProductDTL.ContextID = iContextID;
                        SalesPackingProductDTL.LocationID = GlobalFunctions.LoginLocationID;
                        SalesPackingProductDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        if (SalesPackingProductDTL.FK_RateID == 0)
                        {
                            SalesPackingProductDTL.FK_RateID = null;
                        }
                        if (SalesPackingProductDTL.FK_BatchID == 0)
                        {
                            SalesPackingProductDTL.FK_BatchID = null;
                        }
                        if (db.SalesPackingProductDTLs.Where(x => x.id == SalesPackingProductDTL.id).ToList().Count == 0)
                        {
                           
                            db.SalesPackingProductDTLs.AddObject(SalesPackingProductDTL);
                        }
                        else
                        {
                           
                            db.ObjectStateManager.ChangeObjectState(SalesPackingProductDTL, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion
                
                #region Edit Unlock
                if (!NewRecord)
                {
                    aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.SalesPacking, entSalesPackingHDR.id);
                }
                #endregion
                db.SaveChanges();
                
                if(FromOtherForm)
                {
                    SelectedVoucherID = entSalesPackingHDR.id;
                    SelectedVoucherNo = entSalesPackingHDR.VoucherNo;
                    DialogResult = DialogResult.OK;
                    this.Close();
                }
                return true;
            }
            catch (DbEntityValidationException ex)
            {
                foreach (DbEntityValidationResult item in ex.EntityValidationErrors)
                {
                    // Get entry
                    DbEntityEntry entry = item.Entry;
                    string entityTypeName = entry.Entity.GetType().Name;
                    // Display or log error messages
                    foreach (DbValidationError subItem in item.ValidationErrors)
                    {
                        string message = string.Format("Error '{0}' occurred in {1} at {2}",
                                 subItem.ErrorMessage, entityTypeName, subItem.PropertyName);
                        ExceptionManager.Publish(ex);
                        atMessageBox.Show(message);
                    }
                }
                return false;
            }
			catch(UpdateException updEx)
            {				
				db.DetachAllEntities();
				if(updEx.InnerException != null)
				{
					if(updEx.InnerException.Message.Contains("UC_SalesPackingVoucherNo"))
					{
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.TypeWiseVoucherSeries) || !GlobalFunctions.GetANISettings((int)ENANISettings.DisableSequenceConfiguration))
                        {
                            int _Type = 0;
                            SalesPackingHDR _sales = db.SalesPackingHDRs.Where(x => x.VoucherNo == txtVoucherNo.Text && x.FK_SalesType != _Type && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).SingleOrDefault();
                            if (_sales != null)
                            {
                                atMessageBox.Show(MessageKeys.MsgVoucherNumberAlreadyExistsInAnotherType);
                                return false;
                            }
                        }
						return PurchaseInvoiceView_atSaveClick(source, e);						
					}
				}

				ExceptionManager.Process(updEx, ENOperation.Save);				
				return false;

            }
            catch (Exception ex)
            {
				db.DetachAllEntities();
				ExceptionManager.Process(ex, ENOperation.Save);
				return false; 
            }
        }
        private void PurchaseInvoiceView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.MVTransactionType =(int)ENMVMTTransactionType.SalesPacking;
            }
            catch (Exception ex)
            {
				ExceptionManager.Process(ex, ENOperation.BeforeSearch);                
            }
        }
        private bool PurchaseInvoiceView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() == null) { return false; }
                Clear();
                SalesSearch entSalesSearch = new SalesSearch();
                ReLoadData(e.GetSelectedEntity().Cast(entSalesSearch).Id);
               
            }
            catch (Exception ex)
            {
				ExceptionManager.Process(ex, ENOperation.AfterSearch);                
            }
            return true;
        }
        private bool PurchaseInvoiceView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    CancelInvoice();
                }
                else
                {
                    DeleteInvoice();
                }
                NewClick();
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                return true;
            }
            catch (Exception ex)
            {
				ExceptionManager.Process(ex, ENOperation.Delete);
                return false;
            }
        }
        private void PurchaseInvoiceView_atAfterDelete(object source)
        {
            NewClick();
        }
		private void SalesPackingView_atAfterEditClick(object source, EditClickEventArgs e)
		{
            //cmbCurrency_SelectedIndexChanged(source, e);
			ApplyLoginUserSettings();
		}

		private bool SalesPackingView_atEditClick(object source, EditClickEventArgs e)
		{
            if (entSalesPackingHDR.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show("You can't edit transactions of other branch!");
                return false;
            }
            if (aniHelper.IsEditLocked(ENMVMTTransactionType.SalesPacking, dtVoucherDate.Value, entSalesPackingHDR.id))
			{
				atMessageBox.Show(MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
				return false;
			}
			//if(GlobalFunctions.blnUsrBlockEditingofOtherSalesMansTransactions && cmbSalesMan.SelectedValue != null
			//  && cmbSalesMan.SelectedValue.ToInt32() != GlobalFunctions.iLoginSalesManID)
			//{
			//	atMessageBox.Show("You don't have the previlege for editing other sales man's voucher!");
			//	return false;
			//}
            //if (blnSanctioningRequired && GlobalFunctions.blnMultiSanctioningLevel)
            //{
            //    if (entSalesPackingHDR.SanctioningLevel != GlobalFunctions.iUsrSanctionLevel)
            //    {
            //        atMessageBox.Show("You can't edit transactions in other sanctioning level!");
            //        return false;
            //    }
            //}
            
            blnBlockGrid = false;
            blnBlockExceptRate = false;
            return true;
		}

        #endregion
        #region Grid Events
        private void dgDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            try
            {
              
                if (e.Control is DataGridViewComboBoxEditingControl)
                {
                    cb = (DataGridViewComboBoxEditingControl)e.Control;
                    if (cb != null)
                    {
						cb.DropDownStyle = IsNewComboItemAllowed(dgDetails.CurrentCell.OwningColumn)
							? ComboBoxStyle.DropDown
							: ComboBoxStyle.DropDownList;
                        cb.AutoCompleteMode = AutoCompleteMode.Suggest;
                        cb.Validated -= new EventHandler(cb_Validated);
                        cb.Validated += new EventHandler(cb_Validated);
                        cb.Validating -= new CancelEventHandler(cb_Validating);
                        cb.Validating += new CancelEventHandler(cb_Validating);
                        cb.KeyDown -= new KeyEventHandler(cb_KeyDown);
                        cb.KeyDown += new KeyEventHandler(cb_KeyDown);
						cb.SelectedIndex = -1;
                        cb.Focus();
                    }

                }
                if (e.Control is DataGridViewTextBoxEditingControl)
                {
                    textbox = (DataGridViewTextBoxEditingControl)e.Control;
                    if (textbox != null)
                    {
                        textbox.KeyPress -= new KeyPressEventHandler(textbox_KeyPress);
                        textbox.KeyPress += new KeyPressEventHandler(textbox_KeyPress);
                        textbox.KeyUp -= new KeyEventHandler(textbox_KeyUp);
                        textbox.KeyUp += new KeyEventHandler(textbox_KeyUp);
                        textbox.KeyDown -= new KeyEventHandler(textbox_KeyDown);
                        textbox.KeyDown += new KeyEventHandler(textbox_KeyDown);

                    }
                }
            }
            catch (Exception ex)
            {
				ExceptionManager.Process(ex);
            }
        }
        void textbox_KeyDown(object sender, KeyEventArgs e)
        {
			sKeyChar = string.Empty;
            if (e.KeyCode == Keys.Return)
            {
                if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
                {
                    int index = dgDetails.SelectedCells[0].OwningRow.Index;
                    if (textbox.Text.Trim() != "")
                    {
                        if (textbox.Text.Trim() != "" && textbox.Text.Trim() != dgDetails.CurrentCell.Tag.ToString2())
                        {
                            if (FillBarcodeDetails(textbox.Text) && GlobalFunctions.blnUsingBarcodeSales)
                            {
                                if (!blnOnMerging)
                                {
                                    dgDetails.CurrentCell = dgDetails.Rows[index + 1].Cells[col_Code.Name];
                                }

                                e.Handled = true;
                                blnOnMerging = false;
                                return;
                            }
                            else
                            {
                                //  textbox.Text = "";
                            }
                        }
                    }
                    dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_Code.Index + 1];
                }
                else if (dgDetails.CurrentCell.OwningColumn.Name == col_Product.Name)
                {
                    int index = dgDetails.SelectedCells[0].OwningRow.Index;
                    if (textbox.Text.Trim() == "")
                    {
                        e.Handled = true;
                    }
                    else
                    {
                        if (col_Batch.Visible)
                        {
                            dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_Batch.Index];
                        }
                        else if (col_Unit.Visible)
                        {
                            dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_Unit.Index];
                        }
                        else if (col_MultiRate.Visible)
                        {
                            dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_MultiRate.Index];
                        }
                        else
                        {
                            dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_Qty.Index];
                        }
                    }
                }
            }
           
           
           
        }
        void textbox_KeyUp(object sender, KeyEventArgs e)
        {

            
           
        }     
        void cb_KeyDown(object sender, KeyEventArgs e)
        {
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Batch.Name)
            {

                if (e.KeyCode == Keys.F5)
                {
                    if (cb.SelectedIndex == -1 && cb.Text != "")
                    {
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.CreateNewBarchOnSalesInvoice))
                        {
                            ShowNewBatch(cb.Text);
                        }
                    }
                    else
                    {
                        if (cb.SelectedValue != null)
                            EditBatch(cb.SelectedValue.ToString().ToInt32());
                    }

                }
            }
           
        }
        void cb_Validating(object sender, CancelEventArgs e)
        {
            // Create New Product If Not Exist
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Product.Name)
            {
                if (dgDetails.LastKey == Keys.Enter)
                {
                    if (cb.SelectedIndex == -1 && cb.Text != "")
                    {
                        NewProductView frm = new NewProductView(0, iContextID);
                        if (frm.ShowDialog() == DialogResult.OK)
                        {

                        }
                    }
                }
            }
            //Create New Batch if Not Exist
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Batch.Name)
            {
                if (dgDetails.LastKey == Keys.Enter)
                {
                    if (cb.SelectedIndex == -1 && cb.Text != "")
                    {
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.CreateNewBarchOnSalesInvoice))
                        {
                            ShowNewBatch(cb.Text);
                        }
                    }
                }
               
            }

        }
        void textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
			sKeyChar = e.KeyChar.ToString();
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name )
            {
                if (Char.IsDigit(e.KeyChar)) return;
                if (Char.IsControl(e.KeyChar)) return;
                if ((e.KeyChar == '.') && ((sender as TextBox).Text.Contains('.') == false)) return;
                if ((e.KeyChar == '.') && ((sender as TextBox).SelectionLength == (sender as TextBox).TextLength)) return;
                e.Handled = true;
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
            {
                dgDetails.NotifyCurrentCellDirty(true);
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Product.Name)
            {
                if (e.KeyChar.IsNotValidSearchChar()) { return; }
                if (e.Handled) { return; }

                e.Handled = true;
                dgDetails.NotifyCurrentCellDirty(true);

                int _SelectedProduct;
                int iDepoID = 0;
                ItemSearchView frm = new ItemSearchView(textbox.GetCharInsertText(e.KeyChar), ENMVMTTransactionType.Sales, ENMVMTTransactionType.Sales, null, iDepoID, iIsRawMaterial: 0);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (frm.selectedProductID == 0)
                    {
                        atACC.ANI.Masters.ProductView prd = new Masters.ProductView(frm.selectedProductCode, frm.selectedProductName);
                        if (prd.ShowDialog() == DialogResult.OK)
                        {
                            _SelectedProduct = prd.SelectedProductID;
                        }
                        else
                        {
                            _SelectedProduct = 0;
                        }
                    }
                    else
                    {
                        _SelectedProduct = frm.selectedProductID;
                    }
                    if (_SelectedProduct == 0) { textbox.Text = ""; return; }
                    FillProductDetailsFromID(_SelectedProduct);
                    LoadGridCombosRowWise(dgDetails.CurrentRow, _SelectedProduct);
                    #region Popup Selection
                    if (GlobalFunctions.blnPopupSelectionForBatchUnitMultiRate)
                    {
                        IInventoryDTL2 _invDtl = (IInventoryDTL2)dgDetails.CurrentRow.DataBoundItem;
                        if (GlobalFunctions.blnBatch && frm.SelectedBatchID != 0) // Batch Popup
                        {
                            _invDtl.FK_BatchID = frm.SelectedBatchID;
                        }
                        else
                        {
                            _invDtl.FK_BatchID = null;
                        }
                        if (GlobalFunctions.blnUnit && frm.SelectedUnitID != 0) // Unit Popup
                        {
                            _invDtl.FK_UnitID = frm.SelectedUnitID;
                        }
                        else
                        {
                            _invDtl.FK_UnitID = null;
                        }
                        if (GlobalFunctions.blnMultiRate && frm.SelectedMultiRateID != 0) // MultiRate Popup
                        {
                            _invDtl.FK_RateID = frm.SelectedMultiRateID;
                        }
                        else
                        {
                            _invDtl.FK_RateID = null;
                        }
                        dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_Product.Name];
                        SelectProductDetails();
                        ANICommon.ShowSerialNumbers(getCurrent(), entSalesPackingHDR.id, ENMVMTTransactionType.SalesPacking);
                        CalcNetTotal();
                        if (GlobalFunctions.blnUserType1)
                        {
                            dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_UserType1.Name];
                            return;
                        }
                        if (GlobalFunctions.blnUserType2)
                        {
                            dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_UserType2.Name];
                            return;
                        }
                        if (GlobalFunctions.blnUserType3)
                        {
                            dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_UserType3.Name];
                            return;
                        }
                        if (GlobalFunctions.blnUserType4)
                        {
                            dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_UserType4.Name];
                            return;
                        }
                        if (GlobalFunctions.blnItemNote)
                        {
                            dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_ItemNote.Name];
                            return;
                        }
                        dgDetails.CurrentCell = dgDetails.CurrentRow.Cells[col_Qty.Name];
                    }
                    #endregion
                }
                else
                {
                    textbox.Text = "";
                }
            }
        }
        void cb_Validated(object sender, EventArgs e)
        {
            try
            {
                
                SalesPackingProductDTL pdtl = getCurrent();
                if (pdtl == null) { return; }
                if (dgDetails.CurrentCell.OwningColumn.Name == col_UserType1.Name)
                {
                    if (cb.SelectedIndex == -1)
                    {
                        if (cb.Text.Trim() != "")
                        {
                          AddToUserType1(cb.Text);
                        }
                        dgDetails.CurrentCell.Value = cb.Text;
                    }
                }
                if (dgDetails.CurrentCell.OwningColumn.Name == col_UserType2.Name)
                {
                    if (cb.SelectedIndex == -1)
                    {
                        if (cb.Text.Trim() != "")
                        {
                            AddToUserType2(cb.Text);
                        }
                        dgDetails.CurrentCell.Value = cb.Text;
                    }
                }
                if (dgDetails.CurrentCell.OwningColumn.Name == col_UserType3.Name)
                {
                    if (cb.SelectedIndex == -1)
                    {
                        if (cb.Text.Trim() != "")
                        {
                            AddToUserType3(cb.Text);
                        }
                        dgDetails.CurrentCell.Value = cb.Text;
                    }
                }
                if (dgDetails.CurrentCell.OwningColumn.Name == col_UserType4.Name)
                {
                    if (cb.SelectedIndex == -1)
                    {
                        if (cb.Text.Trim() != "")
                        {
                            AddToUserType4(cb.Text);
                        }
                        dgDetails.CurrentCell.Value = cb.Text;
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }


        }
        private void dgDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            //e.Cancel = true;
        }
        private void dgDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (onLoad) { return; }
            if (e.RowIndex == -1) { return; }
            if (dgDetails.CurrentCell.Tag.ToString2() == dgDetails.CurrentCell.Value.ToString2()) { return; }

            
            if (dgDetails.CurrentCell is DataGridViewComboBoxCell)
            {
                if (dgDetails.CurrentCell.OwningColumn.Name == col_UserType1.Name || dgDetails.CurrentCell.OwningColumn.Name == col_UserType2.Name
                   || dgDetails.CurrentCell.OwningColumn.Name == col_UserType3.Name || dgDetails.CurrentCell.OwningColumn.Name == col_UserType4.Name)
                {
                    if (GlobalFunctions.iMVRateSelection == (int)ENMVRateSelection.Product_Batch_MultiRate_UserType
                        || GlobalFunctions.iMVRateSelection == (int)ENMVRateSelection.Product_Batch_UserType
                        || GlobalFunctions.iMVRateSelection == (int)ENMVRateSelection.Product_MultiRate_UserType
                        || GlobalFunctions.iMVRateSelection == (int)ENMVRateSelection.Product_UserType
                        )
                    {
                        DataGridViewComboBoxCell cb = (DataGridViewComboBoxCell)dgDetails.CurrentCell;
                        if (cb.Value != null)
                        {
                            SelectProductDetails();
                        }
                    }

                }
                else
                {
                    DataGridViewComboBoxCell cb = (DataGridViewComboBoxCell)dgDetails.CurrentCell;
                    if (cb.Value != null)
                    {
                        SelectProductDetails();
                    }
                }
            }
            CalcNetTotal();
        }
        private void dgDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (onLoad) { return; }
            if (e.RowIndex == -1) { return; }
            
            if (dgDetails.CurrentRow != null)
                RefreshProductInfo();

            if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
            {
                dgDetails.BeginEdit(true);
                //dgDetails.EndEdit();
            }
        }
        private void dgDetails_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            

        }
        private void dgDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (onLoad) { return; }
            if (e.RowIndex == -1) { return; }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name)
            {
                if (e.FormattedValue == null || e.FormattedValue.ToString2().Trim() == "")
                {
                    //    e.Cancel = true;
                }
            }
            
            
        }
        private void dgDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            LoadCurrentSerialNo();
            LoadFullSerialNo();
            CalcNetTotal();
        }
        private void dgDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                if (dgDetails.CurrentCell.OwningColumn.Name == col_Batch.Name)
                {
                    if (dgDetails.CurrentCell.Value != null)
                    {
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.EditBarchOnSalesInvoice))
                        {
                            int batchid = dgDetails.CurrentCell.Value.ToString().ToInt32();
                            EditBatch(batchid);
                            e.Handled = true;
                        }
                    }
                }
            }
            
        }
        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            
            LoadCurrentSerialNo();
        }
        #endregion
        #region Control Events
        
        private void btnAdditional_Click(object sender, EventArgs e)
        {
            //frmSalesPackingAdditional frm = new frmSalesPackingAdditional(entSalesPackingHDR,entStateCodes);
            //if (frm.ShowDialog() == DialogResult.OK)
            //{

            //}
        }
        
        
        private void btnAnalysis_Click(object sender, EventArgs e)
        {
            try
            {
                //frmSalesPackingAnalysis frm = new frmSalesPackingAnalysis(entSalesPackingAnalysisDTLs, entAnalysisTypes, entAnalysisValues, NumberFormat, lblGrandTotal.Value);
                //if (frm.ShowDialog() == DialogResult.OK)
                //{

                //}
            }
            catch (ArgumentOutOfRangeException)
            {

            }
            catch (IndexOutOfRangeException)
            {

            }
            catch (Exception ex)
            {
				ExceptionManager.Process(ex);
            }
        }
        
        private void PurchaseInvoiceView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control)
            {
                switch (e.KeyCode)
                {
                    case Keys.F6:
                        
                        PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
                        printInvoice.SetPrintFormat("Sales Packing", 0);
                        break;
                    case Keys.F5:
                        GlobalFunctions.SetLocalSettings((int)ENLocalSettings.SalesHistory,!GlobalFunctions.blnSalesHistory);
                        GlobalFunctions.blnSalesHistory = !GlobalFunctions.blnSalesHistory;
                        atNotify.Visible = true;
                        atNotify.BalloonTipTitle = MessageKeys.MsgApplicationName;
                        atNotify.BalloonTipText = "Sales Packing History " + (GlobalFunctions.blnSalesHistory ? "Enabled" : "Disabled");
                        atNotify.Icon = SystemIcons.Application;
                        atNotify.ShowBalloonTip(500);
                        
                        break;

                    case Keys.F2:
                        btnNewParty_Click(sender, e);
                        break;
                    
                    case Keys.F12:
                        ShowStockMonitor();
                        break;
                    case Keys.F7:
                        if (!GlobalFunctions.blnMultiRate) { return; }
                        MultirateView frmMultirate = new MultirateView();
                        if (frmMultirate.ShowDialog() == DialogResult.OK)
                        {
                            iBillMultirate = frmMultirate.iMultiRateID;
                            fillMultiRate();
                        }
                        break;
                }
                return;
            }


            switch (e.KeyCode)
            {
                case Keys.F3:
                    if (btnAdditional.Enabled && btnAdditional.Visible) { btnAdditional_Click(sender, e); }
                    break;
                case Keys.F5:
                    if (btnAnalysis.Enabled && btnAnalysis.Visible && dgDetails.CurrentCell.OwningColumn.Name != col_Batch.Name) 
                    { btnAnalysis_Click(sender, e); }
                    break;
                case Keys.F9:
                    dgDetails.Focus();
                    break;
            }
        }
        
        
        private void btnNewParty_Click(object sender, EventArgs e)
        {
            atACC.ADM.Masters.PartyView frm = new ADM.Masters.PartyView(true);
            frm.EditButton.Enabled = false;
            frm.NewButton.Enabled = false;
            frm.DeleteButton.Enabled = false;
            frm.SearchButton.Enabled = false;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.CurrentParty != null)
                {
                    AccountLedger accountLedger = db.AccountLedgers.Where(x => x.id == frm.CurrentParty.FK_Account).SingleOrDefault();
                    if (accountLedger != null)
                    {
                        entCashorParty.Add(accountLedger);
                    }
                    objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
                    cmbParty.SelectedValue = frm.CurrentParty.FK_Account;
                }
            }
        }

        

        private void dtVoucherDate_ValueChanged(object sender, EventArgs e)
        {
            
        }

        private void dgDetails_Enter(object sender, EventArgs e)
        {
            dgBoxes.CurrentCell = null;
        }

        private void dgBoxes_Enter(object sender, EventArgs e)
        {
            dgDetails.CurrentCell = null;
        }

        private void dgBoxes_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            CalcNetTotal();
        }

        private void btnAgainstInvoice_Click(object sender, EventArgs e)
        {
            
        }

        private void dgDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (blnBlockGrid) { e.Cancel = true; }            
            dgDetails.CurrentCell.Tag = dgDetails.CurrentCell.Value;
        }


        #endregion

        #region Override Methods
        public override void AfterOnPopulate()
        {
            base.AfterOnPopulate();
            if (entSalesPackingHDR.Cancelled.toBool())
            {
                EditButton.Enabled = false;
                DeleteButton.Enabled = false;
            }
            btnAdditional.Enabled = true;
            pnlProduct.Enabled = true;
            dgDetails.Enabled = true;
            blnBlockGrid = true;
            btnAgainstInvoice.Enabled = true;
        }
        
        public override void onSettingsClick()
        {
            base.onSettingsClick();
            atACC.ADM.Tools.AdminVerificationView frmAdm = new atACC.ADM.Tools.AdminVerificationView();
            if (frmAdm.ShowDialog() == DialogResult.OK)
            {
                if (!frmAdm.blnSuccess)
                {
                    return;
                }
            }
            else
            {
                return;
            }
            SalesSettings sett = new SalesSettings();
            if(sett.ShowDialog()==DialogResult.OK)
            {
                GlobalFunctions.fnLoadANILocalSettings();
            }
        } 
        #endregion

        private bool SalesPackingView_atAfterSave(object source)
        {
            if (GlobalFunctions.blnPrintWhileSavingSales)
            {
                PrintClick();
            }
            initEntities();
            return true;
        }
        private void SalesPackingView_Shown(object sender, EventArgs e)
        {
            if((_iPackingHDRId ?? 0) > 0)
            {
                ReLoadData(_iPackingHDRId ?? 0);
                cmbParty.SelectedValue = _iPartyAccID;                            
                onPopulate();
                AfterOnPopulate();
            }
        }

    }
}
