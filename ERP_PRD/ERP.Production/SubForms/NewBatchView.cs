using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.ProductionORM;
using atACC.Common;
using atACCFramework.BaseClasses;
using atACC.CommonExtensions;
using System.Data.SqlClient;
using atACCFramework.Common;
using atACC.CommonMessages;
namespace atACC.Production.SubForms
{
    public partial class NewBatchView : FormBase
    {
        #region private Variables;
        private int ContextID;
        atACCContextEntities2 db;
        ProductBatch entProductBatch;
		ProductRates entProductRate;
        private int _BatchID;
        private int _CurrentProductID;
        bool NewRec = false;
        string NumberFormat;
        #endregion
        #region constructor
        public NewBatchView(int _ContextID,int _ProductID,string BatchName)
        {
          InitializeComponent();
          db = atContext2.CreateContext();
          NumberFormat = GlobalFunctions.NmChar + db.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Purchase).Single().NoofDecimals.ToString2();
          txtPurchaseRate.Format = NumberFormat;
          txtSalesRate.Format = NumberFormat;
          txtMRP.Format = NumberFormat;
          txtMinimumSalesRate.Format = NumberFormat;
          txtBarcode.Format = NumberFormat;
          NewRec = true;
          ContextID = _ContextID;
          _CurrentProductID = _ProductID;
          txtProduct.Text=  db.Products.Where(x => x.id ==_ProductID).Single().Name;
          txtBatch.Text = BatchName;
          ANIHelper2 _anihelper=new ANIHelper2();
          txtBarcode.Text = _anihelper.GetMaxBatchBarcode();
          dtManfDate.Value = DateTime.Now.ToBegin();
          dtExpDate.Value = DateTime.Now.ToEnd();
		  ProductRates defRate = _anihelper.GetDefaultRate(db, _ProductID);
		  if(defRate != null)
		  {
			  txtPurchaseRate.Value = defRate.PurchaseRate.ToDecimal();
			  txtSalesRate.Value = defRate.SalesRate.ToDecimal();
			  txtMinimumSalesRate.Value = defRate.MinimumSalesRate.ToDecimal();
			  txtMRP.Value = defRate.MRPRate.ToDecimal();
		  }
        }
        public NewBatchView(int _ContextID, int _ProductID, int iBatchID)
        {
            InitializeComponent();
            db = atContext2.CreateContext();
            NumberFormat = GlobalFunctions.NmChar + db.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Purchase).Single().NoofDecimals.ToString2();
            txtPurchaseRate.Format = NumberFormat;
            txtSalesRate.Format = NumberFormat;
            txtMRP.Format = NumberFormat;
            txtMinimumSalesRate.Format = NumberFormat;
            txtBarcode.Format = NumberFormat;
            NewRec = false;
            ContextID = _ContextID;
            _CurrentProductID = _ProductID;
            txtProduct.Text = db.Products.Where(x => x.id == _ProductID).Single().Name;
            entProductBatch = db.ProductBatches.Where(x => x.id == iBatchID).SingleOrDefault();
            txtBatch.Text = entProductBatch.BatchName;
            dtManfDate.Value = (DateTime)entProductBatch.ManufDate;
            dtExpDate.Value = (DateTime)entProductBatch.ExpiryDate;
			entProductRate = db.ProductRates
							.Where(x => x.isDefault == true && x.FK_BatchID == iBatchID && x.FK_ProductID == _ProductID 
									&& x.FK_UnitID == null && x.FK_RateID == null && x.UserType1 == null && x.UserType2 == null 
									&& x.UserType3 == null && x.UserType4 == null).SingleOrDefault();
			if(entProductRate != null)
			{
				txtPurchaseRate.Value = entProductRate.PurchaseRate.GetValueOrDefault();
				txtSalesRate.Value = entProductRate.SalesRate.GetValueOrDefault();
				txtMinimumSalesRate.Value = entProductRate.MinimumSalesRate.GetValueOrDefault();
				txtMRP.Value = entProductRate.MRPRate.GetValueOrDefault();
				txtBarcode.Text = entProductRate.BatchBarcode;
			}
			else
			{
				txtPurchaseRate.Value = 0;
				txtSalesRate.Value = 0;
				txtMinimumSalesRate.Value = 0;
				txtMRP.Value = 0;
				txtBarcode.Text = "";
			}
           
        }
        #endregion
        #region Public Property
        public int BatchID { get { return _BatchID; } }
        #endregion
        #region Private Methods
        private bool isDuplicateBarcode()
        {
            if (NewRec)
            {
                entProductBatch = new ProductBatch();
            }
            DataSet dsResult = new DataSet();
            SqlHelper2 _sqlHelper = new SqlHelper2();
            _sqlHelper.SPName = "spisDuplicateBarcodeBatch";
            SqlParameter _paramBarcode = new SqlParameter("Barcode", SqlDbType.VarChar);
            _paramBarcode.Value = txtBarcode.Text;
            SqlParameter _paramCurrentProdutID = new SqlParameter("CurrentProductID", SqlDbType.VarChar);
            _paramCurrentProdutID.Value = _CurrentProductID;
            SqlParameter _paramCurrentBatchID = new SqlParameter("CurrentBatchID", SqlDbType.VarChar);
            _paramCurrentBatchID.Value = entProductBatch == null ? 0 : entProductBatch.id;
            _sqlHelper.SqlParameters = new List<SqlParameter>();
            _sqlHelper.SqlParameters.Add(_paramBarcode);
            _sqlHelper.SqlParameters.Add(_paramCurrentProdutID);
            _sqlHelper.SqlParameters.Add(_paramCurrentBatchID);

            dsResult = _sqlHelper.ExecuteProcedure();
            if (dsResult.Tables[0].Rows.Count > 0)
            {
                atMessageBox.Show(MessageKeys.MsgBarcode + " " + txtBarcode.Text + " " + MessageKeys.MsgHasAlreadyUsedIn + " " + dsResult.Tables[0].Rows[0]["trtype"].ToString() + " " + MessageKeys.MsgForAnotherProduct);
                return true;
            }
            return false;
        }
        private void OKClick()
        {
            try
            {
                if (isDuplicateBarcode()) { return; }
                if (NewRec)
                {
                    entProductBatch = new ProductBatch();
                }
                entProductBatch.ContextID = ContextID;
                entProductBatch.LocationID = GlobalFunctions.LoginLocationID;
                entProductBatch.LoginUserID = GlobalFunctions.LoginUserID;
                entProductBatch.FK_ProductID = _CurrentProductID;
                entProductBatch.BatchCode = txtBatch.Text;
                entProductBatch.BatchName = txtBatch.Text;
                entProductBatch.ManufDate = dtManfDate.Value;
                entProductBatch.ExpiryDate = dtExpDate.Value;
                if (NewRec)
                {
                    db.ProductBatches.AddObject(entProductBatch);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entProductBatch, EntityState.Modified);
                }

                //Saving to Productrates
                bool NewRate = false;
                if (entProductRate == null)
                {
                    entProductRate = new ProductRates();
                    NewRate = true;
                }
                entProductRate.ContextID = ContextID;
                entProductRate.LocationID = GlobalFunctions.LoginLocationID;
                entProductRate.LoginUserID = GlobalFunctions.LoginUserID;
                entProductRate.FK_ProductID = _CurrentProductID;
                entProductRate.FK_BatchID = entProductBatch.id;
                entProductRate.PurchaseRate = txtPurchaseRate.Value;
                entProductRate.SalesRate = txtSalesRate.Value;
                entProductRate.MinimumSalesRate = txtMinimumSalesRate.Value;
                entProductRate.MRPRate = txtMRP.Value;
                entProductRate.BatchBarcode = txtBarcode.Text;
                entProductRate.isDefault = true;
                if (NewRate)
                {
                    db.ProductRates.AddObject(entProductRate);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entProductRate, EntityState.Modified);
                }

                db.SaveChanges();
                _BatchID = entProductBatch.id;
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        #endregion
        #region Framework Events
        private void btnOK_Click(object sender, EventArgs e)
        {
            OKClick();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        
		private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
		{
			if(e.KeyCode == Keys.Return)
			{
				OKClick();
			}
		}
        #endregion

        private void NewBatchView_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }

		
        
        
    }
}
