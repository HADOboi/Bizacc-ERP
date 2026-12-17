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
namespace atACC.ANI.Transactions
{
    public partial class StockAdjustmentView : FormBase
    {
        #region Private Variables
        atACCContextEntities db;
        List<ProductGroup> entGroups;
        List<Branch> entDepos;
        ANIHelper _anihelper;
        StockUpdationHDR entStockUpdationHdr;
        List<StockUpdationDTL> entStockUpdationDTLs;
        List<StockUpdationClass> entStockUpdations;
        ExcessHDR entExcessHDR;
		ExcessHDR entOldExcessHDR;
        List<ExcessDTL> entExcessDTLs;
		List<ExcessDTL> entOldExcessDTLs;
        ShortageHDR entShortageHDR;
		ShortageHDR entOldShortageHDR;
        List<ShortageDTL> entShortageDTLs;
		List<ShortageDTL> entOldShortageDTLs;
        List<StockAdjustmentSearch> stkAdjSearch;
        bool blnNewRecord;
        ANIHelper aniHelper;
        List<StockUpdationHDR> entStockUpdationHdrs;
        string sKeyChar = "";
        SerializationHelper _serHelper;
        #endregion

        #region Constructor
        public StockAdjustmentView()
        {
            InitializeComponent();
            dgDetails.sGridID = "C071F8E5-41C8-42CE-BB19-63E8AF52DD32";
            db = atContext.CreateContext();
            _anihelper = new ANIHelper();
            _serHelper = new SerializationHelper();
            PopulateCombos();
            ShowToolTip();
            Clear();
            CmbDepo.SelectedIndex = -1;
        }
        #endregion

        #region Populate Entities
        private void PopulateCombos()
        {
            entGroups=_anihelper.GetProductGroups(1);
            cmbGroup.DisplayMember = "Name";
            cmbGroup.ValueMember = "id";
            cmbGroup.DataSource = entGroups;

			int ibranchtype = (int)ENMVBranchType.Depot;
			entDepos = _anihelper.GetBranchs((int)GlobalFunctions.LoginLocationID)
												.Where(x => x.FK_BranchType == ibranchtype).OrderBy(x => x.Name).ToList();
            CmbDepo.DisplayMember = "Name";
            CmbDepo.ValueMember = "id";
            CmbDepo.DataSource = entDepos;
            aniHelper = new ANIHelper();
        }
        private void ShowToolTip()
        {
            ToolTip tooltip = new ToolTip();
            tooltip.SetToolTip(btnimportExcel, "Format : Barcode, Unit, Batch, Qty");

        }
        private void Clear(bool blnRefreshVouchers = true)
        {
            db = atContext.CreateContext();
         
            cmbGroup.SelectedIndex = -1;
            entStockUpdationHdr = new StockUpdationHDR();
            entStockUpdationDTLs = new List<StockUpdationDTL>();
            entStockUpdations = new List<StockUpdationClass>();
            BindGrid();
            dtVoucherDate.Value = DateTime.Now;
            if (blnRefreshVouchers) GetMaxVno();
            entExcessDTLs = new List<ExcessDTL>();
            entExcessHDR = new ExcessHDR();			
            entShortageHDR = new ShortageHDR();
            entShortageDTLs = new List<ShortageDTL>();

			entOldExcessDTLs = new List<ExcessDTL>();
			entOldExcessHDR = new ExcessHDR();
			entOldShortageHDR = new ShortageHDR();
			entOldShortageDTLs = new List<ShortageDTL>();

            blnNewRecord = true;
            lblExcessVNo.Text = "";
            lblShortageVNo.Text = "";
            btnSave.Visible = true;
            
        }
        private void GetMaxVno()
        {
			List<string> _vouchers = db.StockUpdationHDRs.Select(x => x.VoucherNo).ToList();
			if(_vouchers.Count > 0)
			{
                
                upVoucherNo.Value= upVoucherNo.Maximum = _vouchers.Max(x => x.ToInt32())+1;
			}
			else
			{
                upVoucherNo.Value = 1;
			}
        }
        public void MakeTempData()
        {
            try
            {
                if (entStockUpdations != null && entStockUpdations.Where(x => x.FK_ProductID != null).ToList().Count > 0)
                {
                    StockUpdationSerialize _StockUpdationSerialize = new StockUpdationSerialize();
                    entStockUpdationHdr.VoucherNo = upVoucherNo.Value.ToString(); ;
                    entStockUpdationHdr.VoucherDate = dtVoucherDate.Value;

                    entStockUpdationHdr.LocationID = GlobalFunctions.LoginLocationID;
                    entStockUpdationHdr.LoginUserID = GlobalFunctions.LoginUserID;
                    entStockUpdationHdr.LocationID = GlobalFunctions.CurrentFiscalPeriodID;
                    entStockUpdationHdr.FK_DepoID = CmbDepo.SelectedValue.ToInt32();
                    if (cmbGroup.SelectedValue != null)
                    {
                        entStockUpdationHdr.FK_GroupID = cmbGroup.SelectedValue.ToInt32();
                    }
                    _StockUpdationSerialize.entStockUpdationHDR = entStockUpdationHdr;
                    _StockUpdationSerialize.entStockUpdations = entStockUpdations;
                    
                    _StockUpdationSerialize.VoucherNo = entStockUpdationHdr.VoucherNo;
                    _StockUpdationSerialize.VoucherDate = DateTime.Now;
                    _StockUpdationSerialize.Party = "";
                    _serHelper.CreateStockUpdation(_StockUpdationSerialize);
                }
            }
            catch (Exception)
            {
                atMessageBox.Show(MessageKeys.MsgSpecialCharactersWillNotBeAllowedWhileTemporaryFileCreationPleaseModifyTheVoucherNumberSeries);
            }
        }
        private void ImportExcel()
        {
            try
            {
                if (CmbDepo.SelectedValue == null)
                {
                    MessageBox.Show("Depo Must be Selected!");
                    return;
                }
                this.Cursor = Cursors.WaitCursor;
                DataTable dtOS = new DataTable();
                dtOS = ExcelExport.ImportFromExcelOS();
                if (dtOS == null) { this.Cursor = Cursors.Default; return; }
                
                if (dtOS.Rows.Count > 0)
                {

                    entStockUpdations = new List<StockUpdationClass>();
                    List<PDTClass> entPDTs = new List<PDTClass>();
                    foreach(DataRow drow in dtOS.Rows)
                    {
                        PDTClass _pdtClass = new PDTClass();
                        _pdtClass.Barcode= drow["Barcode"].ToString();
                        _pdtClass.Unit= drow["Unit"].ToString();
                        _pdtClass.Qty = drow["Qty"].ToString().ToDecimal();
                        _pdtClass.Batch = drow["Batch"].ToString();
                        var pr = db.ProductRates.Where(x => x.UnitBarcode == _pdtClass.Barcode && x.isDefault == true).FirstOrDefault();
                        if (pr != null)
                        {
                            _pdtClass.iproductID = pr.FK_ProductID.toInt32();
                            _pdtClass.iUnitID = pr.FK_UnitID.toInt32();
                           var entPU = db.ProductUnits.Where(x => x.FK_ProductID == _pdtClass.iproductID && x.id == _pdtClass.iUnitID).FirstOrDefault();
                            if (entPU != null)
                            {
                                _pdtClass.cf = entPU.CF==null?1:entPU.CF.ToDecimal();
                            }
                            var entProduct = db.Products.Where(x => x.id == _pdtClass.iproductID).FirstOrDefault();
                            if(entProduct!=null)
                            {
                                _pdtClass.Code = entProduct.Code;
                                _pdtClass.ProductName = entProduct.Name;
                            }
                        }
                        else
                        {
                            var entProduct = db.Products.Where(x => x.Code == _pdtClass.Barcode).FirstOrDefault();
                            if (entProduct != null)
                            {
                                _pdtClass.Code = entProduct.Code;
                                _pdtClass.iproductID = entProduct.id;
                                _pdtClass.Code = entProduct.Code;
                                _pdtClass.ProductName = entProduct.Name;
                                var entPU = db.ProductUnits.Where(x => x.FK_ProductID == _pdtClass.iproductID && x.Name == _pdtClass.Unit).FirstOrDefault();
                                if (entPU != null)
                                {
                                    _pdtClass.iUnitID = entPU.id;
                                    _pdtClass.cf = entPU.CF == null ? 1 : entPU.CF.ToDecimal();
                                }
                                var entPB = db.ProductBatches.Where(x => x.FK_ProductID == _pdtClass.iproductID && x.BatchName == _pdtClass.Batch).FirstOrDefault();
                                if (entPB != null)
                                {
                                    _pdtClass.iBatchID = entPB.id;
                                }

                            }
                            else
                            {
                                continue;
                            }
                        }
                        _pdtClass.BaseQty = _pdtClass.Qty * ((_pdtClass.cf == 0) ? 1 : _pdtClass.cf);
                        entPDTs.Add(_pdtClass);
                    }
                    
                    var results = from p in entPDTs
                                  group p by new { p.Code, p.iBatchID, p.Batch } into g
                                  select new { Code = g.Key.Code,
                                      BatchID = g.Key.iBatchID,
                                      BatchName = g.Key.Batch,
                                      ProductCode = g.First().Code,
                                      ProductName =g.First().ProductName,
                                      SumQty=g.Sum(x=>x.BaseQty),
                                      ProductID=g.First().iproductID
                                  };
                    foreach (var rd in results)
                    {
                        if (rd.ProductID != 0)
                        {
                            int iDepoID = CmbDepo.SelectedValue.ToInt32();
                            DateTime dt = dtVoucherDate.Value.Date;
                            decimal? dcStock = db.Inventories.Where(x => x.FK_DepoID == iDepoID
                            && x.FK_ProductID == rd.ProductID && (x.FK_BatchID ?? 0) == (rd.BatchID ?? 0)
                            && x.InvDate <= dt).Sum(x => x.Stock);

                            StockUpdationClass _stockupdation = new StockUpdationClass();
                            _stockupdation.FK_ProductID = rd.ProductID;
                            _stockupdation.ProductCode = rd.ProductCode;
                            _stockupdation.ProductName = rd.ProductName;
                            _stockupdation.PhysicalStock = rd.SumQty;
                            _stockupdation.BatchID = rd.BatchID;
                            _stockupdation.BatchName = rd.BatchName;
                            _stockupdation.ActualStock = dcStock ?? 0;
                            _stockupdation.Difference = _stockupdation.PhysicalStock - _stockupdation.ActualStock;
                            entStockUpdations.Add(_stockupdation);
                        }
                    }
                    BindGrid();
                    FillSlNos();


                }
                this.Cursor = Cursors.Default;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                atMessageBox.Show(ex.Message);
            }
        }
        private decimal getBatchWiseStock(int iProductID)
        {
            int iDepoID = CmbDepo.SelectedValue.ToInt32();
            DataTable dt = new DataTable();
            SqlHelper _sql = new SqlHelper();
            _sql.SPName = "SPGetBatchWiseStock";
            SqlParameter paramDepo = new SqlParameter("BranchID", iDepoID);
            SqlParameter paramGroup = new SqlParameter("GroupID", 0);
            SqlParameter paramProduct = new SqlParameter("ProductID", iProductID);
            SqlParameter paramAsOnDate = new SqlParameter("AsOnDate", dtVoucherDate.Value.Date);
            _sql.SqlParameters = new List<SqlParameter>();
            _sql.SqlParameters.Add(paramDepo);
            _sql.SqlParameters.Add(paramGroup);
            _sql.SqlParameters.Add(paramProduct);
            _sql.SqlParameters.Add(paramAsOnDate);
            dt = _sql.ExecuteProcedure().Tables[0];
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0]["ActualStock"].ToString().ToDecimal();
            }
            else
            {
                return 0;
            }
        }
        private void PopulateProducts()
        {
            if (cmbGroup.SelectedValue==null) 
            {
                MessageBox.Show("Group Must be Selected!");
                return; 
            }
            if (CmbDepo.SelectedValue == null)
            {
                MessageBox.Show("Depo Must be Selected!");
                return; 
            }
            int iGroupID = cmbGroup.SelectedValue.ToInt32();
            int iDepoID = CmbDepo.SelectedValue.ToInt32();
            DataTable dt = new DataTable();
            SqlHelper _sql = new SqlHelper();
            _sql.SPName = "SPGetBatchWiseStock";
            SqlParameter paramDepo = new SqlParameter("BranchID", iDepoID);
            SqlParameter paramGroup = new SqlParameter("GroupID", iGroupID);
            SqlParameter paramProduct = new SqlParameter("ProductID", 0);
            SqlParameter paramAsOnDate = new SqlParameter("AsOnDate", dtVoucherDate.Value.Date);
            _sql.SqlParameters = new List<SqlParameter>();
            _sql.SqlParameters.Add(paramDepo);
            _sql.SqlParameters.Add(paramGroup);
            _sql.SqlParameters.Add(paramProduct);
            _sql.SqlParameters.Add(paramAsOnDate);
            dt = _sql.ExecuteProcedure().Tables[0];
            entStockUpdations = new List<StockUpdationClass>();
            foreach (DataRow drow in dt.Rows)
            {
                StockUpdationClass _stockupdation = new StockUpdationClass();
                _stockupdation.FK_ProductID = drow["FK_ProductID"].ToString().ToInt32();
                _stockupdation.ProductCode = drow["ProductCode"].ToString();
                _stockupdation.ProductName = drow["ProductName"].ToString();
                if (drow["BatchID"].ToString().ToInt32() != 0)
                {
                    _stockupdation.BatchID = drow["BatchID"].ToString().ToInt32();
                }
                _stockupdation.BatchName = drow["BatchName"].ToString();
                _stockupdation.ActualStock = drow["ActualStock"].ToString().ToDecimal();
                _stockupdation.PhysicalStock = 0;
                _stockupdation.Difference =_stockupdation.PhysicalStock - _stockupdation.ActualStock ;
                entStockUpdations.Add(_stockupdation);
            }
            BindGrid();
            FillSlNos();
            MakeTempData();
        }
        private void AddProduct()
        {
            if (txtproduct.Tag == null)
            {
                atMessageBox.Show("Product Must be Selected!");
                return;
            }
            if (CmbDepo.SelectedValue == null)
            {
                atMessageBox.Show("Depo Must be Selected!");
                return;
            }
            int iProductID = txtproduct.Tag.ToString().ToInt32();
            int iDepoID = CmbDepo.SelectedValue.ToInt32();
            DataTable dt = new DataTable();
            SqlHelper _sql = new SqlHelper();
            _sql.SPName = "SPGetBatchWiseStock";
            SqlParameter paramDepo = new SqlParameter("BranchID", iDepoID);
            SqlParameter paramGroup = new SqlParameter("GroupID", 0);
            SqlParameter paramProduct = new SqlParameter("ProductID", iProductID);
            SqlParameter paramAsOnDate = new SqlParameter("AsOnDate", dtVoucherDate.Value.Date);
            _sql.SqlParameters = new List<SqlParameter>();
            _sql.SqlParameters.Add(paramDepo);
            _sql.SqlParameters.Add(paramGroup);
            _sql.SqlParameters.Add(paramProduct);
            _sql.SqlParameters.Add(paramAsOnDate);
            dt = _sql.ExecuteProcedure().Tables[0];
            if (dt.Rows.Count == 0)
            {
                atMessageBox.Show(MessageKeys.MsgRecordNotFound);
            }
            foreach (DataRow drow in dt.Rows)
            {
                StockUpdationClass _stockupdation = new StockUpdationClass();
                _stockupdation.FK_ProductID = drow["FK_ProductID"].ToString().ToInt32();
                _stockupdation.ProductCode = drow["ProductCode"].ToString();
                _stockupdation.ProductName = drow["ProductName"].ToString();
                if (drow["BatchID"].ToString().ToInt32() != 0)
                {
                    _stockupdation.BatchID = drow["BatchID"].ToString().ToInt32();
                }
                _stockupdation.BatchName = drow["BatchName"].ToString();
                _stockupdation.ActualStock = drow["ActualStock"].ToString().ToDecimal();
                //_stockupdation.PhysicalStock = 0;
                _stockupdation.Difference = _stockupdation.PhysicalStock - _stockupdation.ActualStock;
                entStockUpdations.Insert(0, _stockupdation);
            }
            BindGrid();
            FillSlNos();
            MakeTempData();
            dgDetails.CurrentCell = dgDetails.Rows[0].Cells[colPhysicalStock.Index];
            for (int i = 0; i < dgDetails.Rows.Count; i++)
            {
                dgDetails.Rows[i].DefaultCellStyle.ForeColor = i < dt.Rows.Count ? Color.Red : Color.Black;
            }
            dgDetails.Focus();
        }
        private void BindGrid()
        {
            dgDetails.AutoGenerateColumns = false;
            dgDetails.EndEdit();
            dgDetails.DataSource = null;
            bindDetails.DataSource = null;
            bindDetails.DataSource = entStockUpdations;
            dgDetails.DataSource = bindDetails;
        }
        #endregion

        #region Private Methods
        public void ShowRecord(string strVoucherNo)
        {
            db = atContext.CreateContext();
            entStockUpdationHdr = db.StockUpdationHDRs
                .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                .Where(x => x.VoucherNo == strVoucherNo).SingleOrDefault();
            if (entStockUpdationHdr != null)
            {
                blnNewRecord = false;
                CmbDepo.SelectedValue = entStockUpdationHdr.FK_DepoID;
                if (entStockUpdationHdr.FK_GroupID != null)
                {
                    cmbGroup.SelectedValue = entStockUpdationHdr.FK_GroupID;
                }
                dtVoucherDate.Value = entStockUpdationHdr.VoucherDate.ToDateTime();
                if (entStockUpdationHdr.FK_ExessID != null)
                {
                    entExcessHDR = db.ExcessHDRs.Where(x => x.id == entStockUpdationHdr.FK_ExessID).SingleOrDefault();
                    entExcessDTLs = db.ExcessDTLs.Where(x => x.FK_ExcessHDRID == entStockUpdationHdr.FK_ExessID).ToList();
                    lblExcessVNo.Text = entExcessHDR.VoucherNo;
					GlobalFunctions.CopyData(entExcessHDR, entOldExcessHDR, true);
					entOldExcessDTLs = new List<ExcessDTL>(entExcessDTLs);
                }
                else
                {
                    entExcessHDR = new ExcessHDR();
                    entExcessDTLs = new List<ExcessDTL>();
					entOldExcessHDR = new ExcessHDR();
					entOldExcessDTLs = new List<ExcessDTL>();
                    lblExcessVNo.Text = "";
                }
                if (entStockUpdationHdr.FK_ShortageID != null)
                {
                    entShortageHDR = db.ShortageHDRs.Where(x => x.id == entStockUpdationHdr.FK_ShortageID).SingleOrDefault();
                    entShortageDTLs = db.ShortageDTLs.Where(x => x.FK_ShortageHDRID == entStockUpdationHdr.FK_ShortageID).ToList();
                    lblShortageVNo.Text = entShortageHDR.VoucherNo;
					GlobalFunctions.CopyData(entShortageHDR, entOldShortageHDR, true);
					entOldShortageDTLs = new List<ShortageDTL>(entShortageDTLs);
                }
                else
                {
                    entShortageHDR = new ShortageHDR();
                    entShortageDTLs = new List<ShortageDTL>();
					entOldShortageHDR = new ShortageHDR();
					entOldShortageDTLs = new List<ShortageDTL>();
                    lblShortageVNo.Text = "";
                }
                entStockUpdationDTLs = db.StockUpdationDTLs.Where(x => x.FK_StockUpdationHDRID == entStockUpdationHdr.id).ToList();
                entStockUpdations = new List<StockUpdationClass>();
                foreach (StockUpdationDTL _stkdtl in entStockUpdationDTLs)
                {
                    if (_stkdtl.FK_ProductID != null)
                    {
                        StockUpdationClass _stkclass = new StockUpdationClass();
                        Product p = db.Products.Where(x => x.id == _stkdtl.FK_ProductID).SingleOrDefault();
                        if (p != null)
                        {
                            _stkclass.ProductCode = p.Code;
                            _stkclass.ProductName = p.Name;
                        }
                        if (_stkdtl.FK_BatchID != null)
                        {
                            ProductBatch pb = db.ProductBatches.Where(x => x.id == _stkdtl.FK_BatchID).SingleOrDefault();
                            if (pb != null)
                            {
                                _stkclass.BatchName = pb.BatchName;
                            }
                        }
                        _stkclass.FK_ProductID = _stkdtl.FK_ProductID;
                        _stkclass.BatchID = _stkdtl.FK_BatchID;
                        _stkclass.ActualStock = _stkdtl.ActualStock;
                        _stkclass.Difference = _stkdtl.Difference;
                        _stkclass.FK_StockUpdationHDRID = entStockUpdationHdr.id;
                        _stkclass.PhysicalStock = _stkdtl.PhysicalStock;
                        _stkclass.UserType1 = _stkdtl.UserType1;
                        _stkclass.UserType2 = _stkdtl.UserType2;
                        _stkclass.UserType3 = _stkdtl.UserType3;
                        _stkclass.UserType4 = _stkdtl.UserType4;
                        entStockUpdations.Add(_stkclass);
                    }
                }
                BindGrid();
                FillSlNos();
            }
            else
            {
                Clear(false);
                CmbDepo.SelectedIndex = -1;
            }
        }
        #region Exess
        private string GetSeqNoExcess(string svno)
        {
            int iInventoryTypeID = 0;
            int iDepoID = CmbDepo.SelectedValue == null ? 0 : CmbDepo.SelectedValue.ToString().ToInt32();
            return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Excess, iInventoryTypeID, iDepoID, svno);
        }
        private bool GenerateExcess()
        {
			
            if (entStockUpdations.Where(x => x.FK_ProductID != null && x.Difference > 0).ToList().Count > 0)
			{
				#region Add/Change ExcessHDR
				if(entStockUpdationHdr.FK_ExessID == null)
                {
					entExcessHDR = new ExcessHDR();
                    entExcessHDR.VoucherNo = GetSeqNoExcess("");
                }
                #region Voucher Sanctioning
                bool blnSanctioningRequired = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInExcess);
                if (!blnSanctioningRequired)
                {
                    entExcessHDR.Sanctioned = true;
                }
                else
                {
                    entExcessHDR.Sanctioned = false;
                }
                #endregion
				                
                entExcessHDR.ContextID =(int)EnContextID.ANI_StockAdjustment;
                entExcessHDR.LocationID = GlobalFunctions.LoginLocationID;
                entExcessHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entExcessHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entExcessHDR.VoucherDate = dtVoucherDate.Value;
                entExcessHDR.Remarks = "";
                entExcessHDR.FK_DepoBranchID = CmbDepo.SelectedValue.ToString2().ToInt32();
                entExcessHDR.GrandTotal = 0;
				if(entStockUpdationHdr.FK_ExessID == null)
				{
					db.ExcessHDRs.AddObject(entExcessHDR);
				}
				else
				{
					db.ObjectStateManager.ChangeObjectState(entExcessHDR, System.Data.EntityState.Modified);
				}
				#endregion
				#region Delete Existing ExcessDTL
				List<ExcessDTL> _excessDtls = db.ExcessDTLs.Where(x => x.FK_ExcessHDRID == entExcessHDR.id).ToList();
				foreach(ExcessDTL _excessDtl in _excessDtls)
				{
					db.DeleteObject(_excessDtl);
					aniHelper.DeleteInventory(ref db, ENMVMTTransactionType.Excess, entExcessHDR, _excessDtl);
				}
				#endregion
				#region Add ExcessDTL
				int i = 1;
                entExcessDTLs = new List<ExcessDTL>();
                foreach (StockUpdationClass stkclass in entStockUpdations)
                {
                    if (stkclass.FK_ProductID != null && stkclass.Difference != 0)
                    {
                        if (stkclass.Difference > 0) // Excess
                        {
                            ExcessDTL _newExessDtl = new ExcessDTL();
                            _newExessDtl.FK_ExcessHDRID = entExcessHDR.id;
                            _newExessDtl.ContextID =(int)EnContextID.ANI_StockAdjustment;
                            _newExessDtl.LocationID = GlobalFunctions.LoginLocationID;
                            _newExessDtl.LoginUserID = GlobalFunctions.LoginUserID;
                            _newExessDtl.FK_ProductID = stkclass.FK_ProductID;
                            _newExessDtl.FK_BatchID = stkclass.BatchID;
                            _newExessDtl.FK_UnitID = GetBaseUnitID(stkclass.FK_ProductID);
                            _newExessDtl.UserType1 = stkclass.UserType1;
                            _newExessDtl.UserType2 = stkclass.UserType2;
                            _newExessDtl.UserType3 = stkclass.UserType3;
                            _newExessDtl.UserType4 = stkclass.UserType4;
                            _newExessDtl.Qty = stkclass.Difference;
                            _newExessDtl.Rate = aniHelper.SelectRateFromProduct(_newExessDtl, db, ENMVMTTransactionType.Purchase,null);
                            _newExessDtl.InclusiveRate = _newExessDtl.Rate;
                            _newExessDtl.Amount = _newExessDtl.Rate * _newExessDtl.Qty;
                            _newExessDtl.GrossAmount = _newExessDtl.Amount;
                            if (_newExessDtl.FK_RateID == 0)
                            {
                                _newExessDtl.FK_RateID = null;
                            }
                            if (_newExessDtl.FK_BatchID == 0)
                            {
                                _newExessDtl.FK_BatchID = null;
                            }
                            entExcessDTLs.Add(_newExessDtl);
                            db.ExcessDTLs.AddObject(_newExessDtl);
							aniHelper.SaveInventory(ref db, ENMVMTTransactionType.Excess, entExcessHDR, _newExessDtl);
							
                        }
                    }
					i++;
				}
				#endregion
			}
			else
			{
				#region Delete Existing ExcessHDR and ExcessDTL

				entExcessDTLs = new List<ExcessDTL>();
				List<ExcessDTL> _excessDtls = db.ExcessDTLs.Where(x => x.FK_ExcessHDRID == entExcessHDR.id).ToList();
				foreach(ExcessDTL _excessDtl in _excessDtls)
				{
					db.DeleteObject(_excessDtl);
					aniHelper.DeleteInventory(ref db, ENMVMTTransactionType.Excess, entExcessHDR, _excessDtl);
				}
				ExcessHDR excessHdr = db.ExcessHDRs.Where(x => x.id == entExcessHDR.id).SingleOrDefault();
				if(excessHdr != null)
				{
					db.DeleteObject(excessHdr);
				}

				#endregion
			}
            return true;
        }
		private bool AddExcessToProductRates()
		{
			#region Delete Existing Excess
			aniHelper.RevertPreviousQty(ref db, (int)EnContextID.ANI_StockAdjustment, entOldExcessHDR.id, ENMVMTTransactionType.Excess);

			foreach(ExcessDTL excessDtl in entOldExcessDTLs)
			{
				aniHelper.DeleteCurrentBarcodeTrans(ref db, (int)EnContextID.ANI_StockAdjustment, entOldExcessHDR.id, excessDtl.id, ENMVMTTransactionType.Excess);
			}
			#endregion
			
			#region Add Excess
			int i = 1;
			foreach(ExcessDTL excessDtl in entExcessDTLs)
			{
				if(excessDtl.FK_ProductID != null)
				{
					IInventoryDTL2 inventoryDtl = (IInventoryDTL2)excessDtl;
					entExcessHDR.ContextID = (int)EnContextID.ANI_StockAdjustment;					
					aniHelper.CreateNewBarcode(i++, ref db, entExcessHDR, inventoryDtl, ENMVMTTransactionType.Excess);
				}
			}
			#endregion

			return true;
		}
        #endregion
        #region Shortage
        private string GetSeqNoShortage(string svno)
        {
            int iInventoryTypeID = 0;
            int iDepoID = CmbDepo.SelectedValue == null ? 0 : CmbDepo.SelectedValue.ToString().ToInt32();
            return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Shortage, iInventoryTypeID, iDepoID, svno);
        }
        private bool GenerateShortage()
        {
			
            if (entStockUpdations.Where(x => x.FK_ProductID != null && x.Difference < 0).ToList().Count > 0)
			{
				#region Add/Change ShortageHDR
				if(entStockUpdationHdr.FK_ShortageID == null)
                {
					entShortageHDR = new ShortageHDR();
                    entShortageHDR.VoucherNo = GetSeqNoShortage("");
                }
                #region Voucher Sanctioning
                bool blnSanctioningRequired = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInShortage);
                if (!blnSanctioningRequired)
                {
                    entShortageHDR.Sanctioned = true;
                }
                else
                {
                    entShortageHDR.Sanctioned = false;
                }
                #endregion
                entShortageHDR.ContextID = (int)EnContextID.ANI_StockAdjustment;
                entShortageHDR.LocationID = GlobalFunctions.LoginLocationID;
                entShortageHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entShortageHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entShortageHDR.VoucherDate = dtVoucherDate.Value;
                entShortageHDR.Remarks = "";
                entShortageHDR.FK_DepoBranchID = CmbDepo.SelectedValue.ToString2().ToInt32();
                entShortageHDR.GrandTotal = 0;
				if(entStockUpdationHdr.FK_ShortageID == null)
				{
					db.ShortageHDRs.AddObject(entShortageHDR);
				}
				else
				{
					db.ObjectStateManager.ChangeObjectState(entShortageHDR, System.Data.EntityState.Modified);
				}
				#endregion
				#region Delete Existing ShortageDTL

				List<ShortageDTL> _shortageDtls = db.ShortageDTLs.Where(x => x.FK_ShortageHDRID == entShortageHDR.id).ToList();
				foreach(ShortageDTL _shortageDtl in _shortageDtls)
				{
					db.DeleteObject(_shortageDtl);
					aniHelper.DeleteInventory(ref db, ENMVMTTransactionType.Shortage, entShortageHDR, _shortageDtl);
				}

				#endregion
				#region Add ShortageDTL
				int i = 1;
                entShortageDTLs = new List<ShortageDTL>();
                foreach (StockUpdationClass stkclass in entStockUpdations)
                {
                    if (stkclass.FK_ProductID != null && stkclass.Difference != 0)
                    {
                        if (stkclass.Difference < 0) // Shortage
                        {
                            ShortageDTL _newShortageDtl = new ShortageDTL();
                            _newShortageDtl.FK_ShortageHDRID = entShortageHDR.id;
                            _newShortageDtl.ContextID = (int)EnContextID.ANI_StockAdjustment;
                            _newShortageDtl.LocationID = GlobalFunctions.LoginLocationID;
                            _newShortageDtl.LoginUserID = GlobalFunctions.LoginUserID;
                            _newShortageDtl.FK_ProductID = stkclass.FK_ProductID;
                            _newShortageDtl.FK_BatchID = stkclass.BatchID;
                            _newShortageDtl.FK_UnitID = GetBaseUnitID(stkclass.FK_ProductID);
                            _newShortageDtl.UserType1 = stkclass.UserType1;
                            _newShortageDtl.UserType2 = stkclass.UserType2;
                            _newShortageDtl.UserType3 = stkclass.UserType3;
                            _newShortageDtl.UserType4 = stkclass.UserType4;
                            _newShortageDtl.Qty = stkclass.Difference.ToDecimal()*-1;
                            _newShortageDtl.Rate = aniHelper.SelectRateFromProduct(_newShortageDtl, db, ENMVMTTransactionType.Purchase,null);
                            _newShortageDtl.InclusiveRate = _newShortageDtl.Rate;
                            _newShortageDtl.Amount = _newShortageDtl.Rate * _newShortageDtl.Qty;
                            _newShortageDtl.GrossAmount = _newShortageDtl.Amount;
                            if (_newShortageDtl.FK_RateID == 0)
                            {
                                _newShortageDtl.FK_RateID = null;
                            }
                            if (_newShortageDtl.FK_BatchID == 0)
                            {
                                _newShortageDtl.FK_BatchID = null;
                            }
                            entShortageDTLs.Add(_newShortageDtl);
                            db.ShortageDTLs.AddObject(_newShortageDtl);
							aniHelper.SaveInventory(ref db, ENMVMTTransactionType.Shortage, entShortageHDR, _newShortageDtl);
							
                        }
                    }
					i++;
				}
				#endregion
			}
			else
			{
				#region Delete Existing ShortageHDR And ShortageDTL

				entShortageDTLs = new List<ShortageDTL>();
				List<ShortageDTL> _shortageDtls = db.ShortageDTLs.Where(x => x.FK_ShortageHDRID == entShortageHDR.id).ToList();
				foreach(ShortageDTL _shortageDtl in _shortageDtls)
				{
					db.DeleteObject(_shortageDtl);
					aniHelper.DeleteInventory(ref db, ENMVMTTransactionType.Shortage, entShortageHDR, _shortageDtl);
				}
				ShortageHDR shortageHdr = db.ShortageHDRs.Where(x => x.id == entShortageHDR.id).SingleOrDefault();
				if(shortageHdr != null)
				{
					db.DeleteObject(shortageHdr);
				}

				#endregion
			}
            return true;
        }
		private bool AddShortageToProductRates()
		{
			
			#region Delete Existing Shortage
			aniHelper.RevertPreviousQty(ref db, (int)EnContextID.ANI_StockAdjustment, entOldShortageHDR.id, ENMVMTTransactionType.Shortage);

			foreach(ShortageDTL shortageDtl in entOldShortageDTLs)
			{
				aniHelper.DeleteCurrentBarcodeTrans(ref db, (int)EnContextID.ANI_StockAdjustment, entShortageHDR.id, shortageDtl.id, ENMVMTTransactionType.Shortage);
			}
			#endregion

			#region Add Shortage
			int i = 1;
			foreach(ShortageDTL shortageDtl in entShortageDTLs)
			{
				if(shortageDtl.FK_ProductID != null)
				{
					IInventoryDTL2 inventoryDtl = (IInventoryDTL2)shortageDtl;
					entShortageHDR.ContextID = (int)EnContextID.ANI_StockAdjustment;
					aniHelper.CreateNewBarcode(i++, ref db, entShortageHDR, inventoryDtl, ENMVMTTransactionType.Shortage);
				}
			}
			#endregion
			return true;
		}
        #endregion
        private int? GetBaseUnitID(int? iProductID)
        {
            ProductUnit productUnit = db.ProductUnits.FirstOrDefault(x => x.FK_ProductID == iProductID && x.isBaseUnit == 1);
            return productUnit == null ? null : (int?)productUnit.id;
        }
        private void FillSlNos()
        {
            foreach (DataGridViewRow item in dgDetails.Rows)
            {
                item.Cells[colSlNo.Index].Value = item.Index + 1;
            }
        }
        private bool ValidateSave()
        {
            //if (radGroup.Checked && cmbGroup.SelectedValue == null)
            //{
            //    errPrvdr.SetError(cmbGroup, MessageKeys.MsgGroupMustBeSelected);
            //    cmbGroup.Focus();
            //    return false;
            //}
            if (CmbDepo.SelectedValue == null)
            {
                errPrvdr.SetError(CmbDepo, MessageKeys.MsgDepoMustbeSelected);
                CmbDepo.Focus();
                return false;
            }
            //if (entStockUpdations.Where(x => x.FK_ProductID != null && x.Difference!=0).ToList().Count <= 0)
            //{
            //    MessageBox.Show(MessageKeys.MsgNothingToSave);
            //    return false;
            //}
            if (entStockUpdations.Where(x => x.FK_ProductID != null && x.PhysicalStock == null).ToList().Count > 0)
            {
                atMessageBox.Show("Physical Stock not entered.");
                return false;
            }
            dgDetails.ShowRowErrors = true;
            
            foreach (DataGridViewRow dvrow in dgDetails.Rows)
            {
                dvrow.ErrorText = "";
                if (dvrow.DataBoundItem != null)
                {
                    StockUpdationClass stkclass = (StockUpdationClass)dvrow.DataBoundItem;
                    if (stkclass.FK_ProductID != null && stkclass.Difference != 0)
                    {
                        if (entStockUpdations.Where(x => x.FK_ProductID == stkclass.FK_ProductID
                    && x.BatchID == stkclass.BatchID
                   ).ToList().Count > 1)
                        {
                            dvrow.ErrorText = "Duplicate products not allowed!";
                            dgDetails.CurrentCell = dgDetails.Rows[dvrow.Index].Cells[0];
                            return false;
                        }
                    }
                }
            }
           
             return true;
        }
        private void SaveStockAdjustment()
        {
            if (!ValidateSave()) { return; }

            if (blnNewRecord)
            {
                entStockUpdationHdr = new StockUpdationHDR();
            }
            entStockUpdationHdr.VoucherNo = upVoucherNo.Value.ToString(); ;
            entStockUpdationHdr.VoucherDate = dtVoucherDate.Value;
            
            entStockUpdationHdr.LocationID = GlobalFunctions.LoginLocationID;
            entStockUpdationHdr.LoginUserID = GlobalFunctions.LoginUserID;            
            entStockUpdationHdr.FK_DepoID = CmbDepo.SelectedValue.ToInt32();
            if (cmbGroup.SelectedValue != null)
            {
                entStockUpdationHdr.FK_GroupID = cmbGroup.SelectedValue.ToInt32();
            }
            entStockUpdationHdr.ContextID = (int)EnContextID.ANI_StockAdjustment;
            entStockUpdationHdr.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
            #region Make Excess And Shortage
            GenerateExcess();
            GenerateShortage();
			entStockUpdationHdr.FK_ExessID = (entExcessDTLs.Count > 0) ? (int?)entExcessHDR.id : null;
			entStockUpdationHdr.FK_ShortageID = (entShortageDTLs.Count > 0) ? (int?)entShortageHDR.id : null; 

            #endregion
            if (blnNewRecord)
            {
                db.StockUpdationHDRs.AddObject(entStockUpdationHdr);
            }
            else
            {
                db.ObjectStateManager.ChangeObjectState(entStockUpdationHdr, System.Data.EntityState.Modified);
            }
            
            #region Delete Existing
            List<StockUpdationDTL> _stockupdationdtls = db.StockUpdationDTLs.Where(x => x.FK_StockUpdationHDRID == entStockUpdationHdr.id).ToList();
            foreach (StockUpdationDTL _stockdtl in _stockupdationdtls)
            {
                db.DeleteObject(_stockdtl);
            }
            #endregion
          
            entStockUpdationDTLs = new List<StockUpdationDTL>();
            foreach (StockUpdationClass stkclass in entStockUpdations)
            {
                if (stkclass.FK_ProductID != null)
                {
                    StockUpdationDTL _stockdtl = new StockUpdationDTL();
                    _stockdtl.FK_ProductID = stkclass.FK_ProductID;
                    _stockdtl.FK_BatchID = stkclass.BatchID;
                    _stockdtl.ActualStock = stkclass.ActualStock;
                    _stockdtl.Difference = stkclass.Difference;
                    _stockdtl.FK_StockUpdationHDRID = entStockUpdationHdr.id;
                    _stockdtl.PhysicalStock = stkclass.PhysicalStock;
                    _stockdtl.UserType1 = stkclass.UserType1;
                    _stockdtl.UserType2 = stkclass.UserType2;
                    _stockdtl.UserType3 = stkclass.UserType3;
                    _stockdtl.UserType4 = stkclass.UserType4;
                    _stockdtl.ContextID = (int)EnContextID.ANI_StockAdjustment;
                    entStockUpdationDTLs.Add(_stockdtl);
                    db.StockUpdationDTLs.AddObject(_stockdtl);
                }
            }
            db.SaveChanges();
			AddExcessToProductRates();
			AddShortageToProductRates();
			db.SaveChanges();
            atMessageBox.Show(MessageKeys.MsgRecordSavedSuccessfully);
            Clear();
            CmbDepo.SelectedIndex = -1;
            CmbDepo.Focus();
        }
        #endregion

        #region Form Events
        private void StockUpdationView_Load(object sender, EventArgs e)
        {
			dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
			dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            colBatch.Visible = GlobalFunctions.blnBatch;
            colUserType1.Visible = colUserType2.Visible = colUserType3.Visible = colUserType4.Visible = false;
            //colUserType1.Visible = GlobalFunctions.blnUserType1;
            //colUserType2.Visible = GlobalFunctions.blnUserType2;
            //colUserType3.Visible = GlobalFunctions.blnUserType3;
            //colUserType4.Visible = GlobalFunctions.blnUserType4;
            colUserType1.HeaderText = Common.GlobalFunctions.UserType1Caption;
            colUserType2.HeaderText = Common.GlobalFunctions.UserType2Caption;
            colUserType3.HeaderText = Common.GlobalFunctions.UserType3Caption;
            colUserType4.HeaderText = Common.GlobalFunctions.UserType4Caption;
            if (GlobalFunctions.boolSubScriptionExpired)
            {
                btnSave.Visible = false;
            }
        }
        private void pnlBottom_Paint(object sender, PaintEventArgs e)
        {

        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
            CmbDepo.SelectedIndex = -1;
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!blnNewRecord)
            {
                if (MessageBox.Show(MessageKeys.MsgAreYouSureToDeleteThisStockAdjustmentVoucher, "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }
				#region Delete Excess Productrates

				aniHelper.RevertPreviousQty(ref db, (int)EnContextID.ANI_StockAdjustment, entOldExcessHDR.id, ENMVMTTransactionType.Excess);

				foreach(ExcessDTL excessDtl in entOldExcessDTLs)
				{
					aniHelper.DeleteCurrentBarcodeTrans(ref db, (int)EnContextID.ANI_StockAdjustment, entOldExcessHDR.id, excessDtl.id, ENMVMTTransactionType.Excess);
				}

				#endregion
				#region Delete Shortage Productrates

				aniHelper.RevertPreviousQty(ref db, (int)EnContextID.ANI_StockAdjustment, entOldShortageHDR.id, ENMVMTTransactionType.Shortage);

				foreach(ShortageDTL shortageDtl in entOldShortageDTLs)
				{
					aniHelper.DeleteCurrentBarcodeTrans(ref db, (int)EnContextID.ANI_StockAdjustment, entShortageHDR.id, shortageDtl.id, ENMVMTTransactionType.Shortage);
				}

				#endregion
                foreach (StockUpdationDTL _stkdtl in entStockUpdationDTLs)
                {
                    db.DeleteObject(_stkdtl);
                }
                // Deleting Excess
                if (entStockUpdationHdr.FK_ExessID != null)
                {
                    foreach (ExcessDTL _excessDtl in entExcessDTLs)
                    {
                        db.DeleteObject(_excessDtl);
						aniHelper.DeleteInventory(ref db, ENMVMTTransactionType.Excess, entExcessHDR, _excessDtl);
                    }
                    db.DeleteObject(entExcessHDR);
                }
                // Delete Shortage
                if (entStockUpdationHdr.FK_ShortageID != null)
                {
                    foreach (ShortageDTL _shortageDtl in entShortageDTLs)
                    {
                        db.DeleteObject(_shortageDtl);
						aniHelper.DeleteInventory(ref db, ENMVMTTransactionType.Shortage, entShortageHDR, _shortageDtl);
                    }
                    db.DeleteObject(entShortageHDR);
                }
                db.DeleteObject(entStockUpdationHdr);
                db.SaveChanges();
                Clear();
                CmbDepo.SelectedIndex = -1;
                CmbDepo.Focus();
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                MakeTempData();
                SaveStockAdjustment();
                _serHelper.DeleteAllTemp("sup");
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
            
        }
        private void btnShow_Click(object sender, EventArgs e)
        {
            PopulateProducts();
        }
        private void CmbDepo_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgDetails.DataSource = null;
        }
        private void dgDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgDetails.CurrentCell.OwningColumn.Name == colPhysicalStock.Name)
            {
                if (dgDetails.CurrentRow == null) { return; }
                if (dgDetails.CurrentRow.DataBoundItem == null) { return; }
                StockUpdationClass _stkclass =(StockUpdationClass)dgDetails.CurrentRow.DataBoundItem;
                if (_stkclass != null)
                {
                    _stkclass.Difference =_stkclass.PhysicalStock - _stkclass.ActualStock ;
                }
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
        private void upVoucherNo_ValueChanged(object sender, EventArgs e)
        {
            ShowRecord(upVoucherNo.Value.ToString());
        }
        private void tsPrint_Click(object sender, EventArgs e)
        {
            if (entStockUpdationHdr.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint);
                return;
            }
            else
            {
                PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
                printInvoice.PrintOut("Stock Adjustment", entStockUpdationHdr.id, 0, GlobalFunctions.blnPrintPreview);
            }
            return;
        }
        private void tsSearch_Click(object sender, EventArgs e)
        {
            stkAdjSearch = new List<StockAdjustmentSearch>();
            entStockUpdationHdrs = new List<StockUpdationHDR>();
            entStockUpdationHdrs = db.StockUpdationHDRs
                .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
            stkAdjSearch = (from suHDrs in entStockUpdationHdrs
                            join dpts in entDepos on suHDrs.FK_DepoID equals dpts.id
                            select new StockAdjustmentSearch { VoucherNo = suHDrs.VoucherNo, VoucherDate = (DateTime)suHDrs.VoucherDate, Depot = dpts.Name }).ToList();
            Inventory.SubForms.StockAdjustmentSearchView frm = new Inventory.SubForms.StockAdjustmentSearchView(stkAdjSearch);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                upVoucherNo.Value = frm.strVoucherNo.ToInt32();
            }
        }
        #endregion

        private void dgDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            
        }

        private void txtproduct_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { return; }
            if (e.KeyCode == Keys.Escape) { return; }
            if (e.KeyCode == Keys.Back) { return; }
            if (sKeyChar == string.Empty) { return; }

            e.Handled = true;
            int _SelectedProduct;
            int iDepoID = CmbDepo.SelectedValue == null ? 0 : CmbDepo.SelectedValue.ToInt32();

            //atACC.Common.SubForms.ItemSearchView frm = new atACC.Common.SubForms.ItemSearchView(sKeyChar);
            ItemSearchView frm = new ItemSearchView(txtproduct.Text, ENMVMTTransactionType.Purchase, ENMVMTTransactionType.Purchase, null, iDepoID, 0, -1);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                _SelectedProduct = frm.selectedProductID;
                txtproduct.Text = frm.selectedProductName;
                txtproduct.Tag = frm.selectedProductID; 
                AddProduct();
                txtproduct.Text = "";
                txtproduct.Tag = null;
            }
            else
            {
                txtproduct.Text = "";
            }
        }

        private void txtproduct_KeyPress(object sender, KeyPressEventArgs e)
        {
            
            sKeyChar = e.KeyChar.ToString();
            
        }

        private void txtproduct_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Return)
            {
                e.Handled = true;
            }
            sKeyChar = string.Empty;
        }

        private void radProduct_CheckedChanged(object sender, EventArgs e)
        {
            txtproduct.Enabled = radProduct.Checked;
            Clear();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
           
        }

        private void radGroup_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnimportExcel_Click(object sender, EventArgs e)
        {
            ImportExcel();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int startRow = dgDetails.CurrentCell != null ? dgDetails.CurrentCell.RowIndex + 1 : 0;
            int iRow;

            for (iRow = startRow; iRow < dgDetails.Rows.Count; iRow ++)
            {
                if (dgDetails.Rows[iRow].Cells[colCode.Index].Value.ToString2().ToUpper().Contains(txtSearch.Text.ToUpper()))
                {
                    dgDetails.CurrentCell = dgDetails.Rows[iRow].Cells[0];
                    break;
                }
                else if (dgDetails.Rows[iRow].Cells[colProduct.Index].Value.ToString2().ToUpper().Contains(txtSearch.Text.ToUpper()))
                {
                    dgDetails.CurrentCell = dgDetails.Rows[iRow].Cells[0];
                    break;
                } 
            }
            if (iRow == dgDetails.Rows.Count) dgDetails.CurrentCell = null;
        }

        private void lblImportTemp_Click(object sender, EventArgs e)
        {
            StockUpdationSerialize _StockUpdationSerialize = new StockUpdationSerialize();
            List<StockUpdationSerialize> entStockUpdationSerializes = _serHelper.ReadAllMissingStockUpdation();
            if (entStockUpdationSerializes.Count > 0)
            {
                UnSavedStockUpdationView _missing = new UnSavedStockUpdationView(entStockUpdationSerializes);
                if (_missing.ShowDialog() == DialogResult.OK)
                {
                    if (_missing.SelectedItem != null)
                    {
                        entStockUpdationHdr = _missing.SelectedItem.entStockUpdationHDR;
                        entStockUpdations = _missing.SelectedItem.entStockUpdations;
                        
                        BindGrid();
                        FillSlNos();
                    }
                }
            }
        }
    }
}
