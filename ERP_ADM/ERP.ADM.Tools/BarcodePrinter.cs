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
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACCFramework;
using atACC.Common.SubForms;
namespace atACC.ADM.Tools
{
    public partial class BarcodePrinter : DialogBase
    {
	#region Constructor
        public BarcodePrinter()
        {
            InitializeComponent();
            iContextID = 1124;
			db = atContext.CreateContext();
			objLib = new CommonLibClasses();
			aniHelper = new ANIHelper();
        }
	#endregion
	#region PrivateVariables
        List<ProductRates> entProductRates;
        atACCContextEntities db;
        CommonLibClasses objLib;
        List<ApplyProductRate> entApplyProductRates;
		ANIHelper aniHelper;
		bool _onLoad = true;
		string _NumberFormat;
	#endregion
	#region Private Methods
        
        private void PopulateUserTypeCaption()
        {
            Col_UserType1.HeaderText = Common.GlobalFunctions.UserType1Caption;
            Col_UserType2.HeaderText = Common.GlobalFunctions.UserType2Caption;
            Col_UserType3.HeaderText = Common.GlobalFunctions.UserType3Caption;
            Col_UserType4.HeaderText = Common.GlobalFunctions.UserType4Caption;
            Col_UserType1.Visible = GlobalFunctions.GetANISettings("UserType1");
            Col_UserType2.Visible = GlobalFunctions.GetANISettings("UserType2");
            Col_UserType4.Visible = GlobalFunctions.GetANISettings("UserType4");
            Col_UserType3.Visible = GlobalFunctions.GetANISettings("UserType3");
        }
        private void InitializeEntities()
        {

			entProductRates = new List<ProductRates>();
			entApplyProductRates = new List<ApplyProductRate>();
            foreach (ProductRates productRate in entProductRates)
            {
                ApplyProductRate applyProductRate = new ApplyProductRate();
                GlobalFunctions.CopyData(productRate, applyProductRate);
				applyProductRate.id = productRate.id;
				applyProductRate.NewPurchaseRate = productRate.PurchaseRate;
				applyProductRate.NewSalesRate = productRate.SalesRate;
				applyProductRate.NewMRPRate = productRate.MRPRate;
				applyProductRate.NewMinimumSalesRate = productRate.MinimumSalesRate;
                entApplyProductRates.Add(applyProductRate);
            }

            var productDtl = (from pr in entApplyProductRates.ToList()
                              join pro in db.Products on pr.FK_ProductID equals pro.id 							  
                              select new { pro, pr }).ToList();
            productDtl.ForEach(x =>
            {
                x.pr.ProductName = x.pro.Name;
				x.pr.ProductCode = x.pro.Code;
  
            });

        }
        private void fnBindGrids()
        {
			List<MultiRate> entMultirates = db.MultiRates.OrderBy(x => x.id).ToList();
			MultiRate defaultMultirate = new MultiRate();
			defaultMultirate.RateName = GlobalFunctions.strDefaultCaption;
			defaultMultirate.id = 0;
			entMultirates.Add(defaultMultirate);
			bindRates.DataSource = null;
			bindRates.DataSource = entMultirates;
			Col_MultiRate.DisplayMember = "RateName";
			Col_MultiRate.ValueMember = "id";
			Col_MultiRate.DataSource = bindRates;

			bindBatches.DataSource = null;
			bindBatches.DataSource = db.ProductBatches.ToList();
			Col_Batch.DisplayMember = "BatchName";
			Col_Batch.ValueMember = "id";
			Col_Batch.DataSource = bindBatches;

			bindUnits.DataSource = null;
			bindUnits.DataSource = db.ProductUnits.ToList();
			Col_Unit.DisplayMember = "Name";
			Col_Unit.ValueMember = "id";
			Col_Unit.DataSource = bindUnits;

			bindApplyRate.DataSource = null;
			bindApplyRate.DataSource = entApplyProductRates;
            dgMain.AutoGenerateColumns = false;
            dgMain.DataSource = null;
            dgMain.DataSource=bindApplyRate;
			dgMain.AllowUserToAddRows = true;
        }
		private void FillFullSlNos()
		{
			foreach(DataGridViewRow item in dgMain.Rows)
			{
				item.Cells[Col_Slno.Name].Value = item.Index + 1;
			}
		}
		private void PopulateGrid()
		{
			db = atContext.CreateContext();
			Clear();
			InitializeEntities();
			fnBindGrids();
			FillFullSlNos();			
		}
		private bool IsNewRecord(ApplyProductRate applyProductRate)
		{
			return applyProductRate.id == 0;
		}
		private void LoadSettings()
		{
			_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;

		}
		private void ApplyGridStyle()
		{
			GlobalFunctions.ApplyNumericCellStyle(_NumberFormat, Col_PurchaseRate, Col_SalesRate, Col_MRPRate,
				Col_MinimumSalesRate, Col_NewPurchaseRate, Col_NewSalesRate, Col_NewMRPRate, Col_NewMinimumSalesRate);

			Col_Unit.Visible = GlobalFunctions.blnUnit;
			Col_MultiRate.Visible = GlobalFunctions.blnMultiRate;
			Col_Batch.Visible = GlobalFunctions.blnBatch;
		}
		private void Clear()
		{
			
		}
		private void CalculateNewPurchaseRate(int? iRateID, decimal dPerc)
		{
			bool blnDefaultRate;
			foreach(ApplyProductRate item in entApplyProductRates)
			{
				blnDefaultRate = iRateID == null && item.FK_BatchID == null && item.FK_RateID == null && item.FK_UnitID == null;
				if((item.FK_RateID == iRateID) || blnDefaultRate)
				{
					item.NewPurchaseRate = item.PurchaseRate * (1 + dPerc / 100);
				}
			}
			bindApplyRate.ResetBindings(false);			
		}

		private void CalculateNewSalesRate(int? iRateID, decimal dPerc)
		{
			bool blnDefaultRate;
			foreach(ApplyProductRate item in entApplyProductRates)
			{
				blnDefaultRate = iRateID == null && item.FK_BatchID == null && item.FK_RateID == null && item.FK_UnitID == null;
				if((item.FK_RateID == iRateID) || blnDefaultRate)
				{
					item.NewSalesRate = item.SalesRate * (1 + dPerc / 100);
				}
			}
			bindApplyRate.ResetBindings(false);
		}

		private void CalculateNewMinSalesRate(int? iRateID, decimal dPerc)
		{
			bool blnDefaultRate;
			foreach(ApplyProductRate item in entApplyProductRates)
			{
				blnDefaultRate = iRateID == null && item.FK_BatchID == null && item.FK_RateID == null && item.FK_UnitID == null;
				if((item.FK_RateID == iRateID) || blnDefaultRate)
				{
					item.NewMinimumSalesRate = item.MinimumSalesRate * (1 + dPerc / 100);
				}
			}
			bindApplyRate.ResetBindings(false);
		}

		private void CalculateNewMRPRate(int? iRateID, decimal dPerc)
		{
			bool blnDefaultRate;
			foreach(ApplyProductRate item in entApplyProductRates)
			{
				blnDefaultRate = iRateID == null && item.FK_BatchID == null && item.FK_RateID == null && item.FK_UnitID == null;
				if((item.FK_RateID == iRateID) || blnDefaultRate)
				{
					item.NewMRPRate = item.MRPRate * (1 + dPerc / 100);
				}
			}
			bindApplyRate.ResetBindings(false);
		}
		private void SetProductRateObjectFromApplyProductRate(ApplyProductRate applyProductRate, ProductRates productRate)
		{
			productRate.ContextID = 1124;
			productRate.LocationID = GlobalFunctions.LoginLocationID;
			productRate.LoginUserID = GlobalFunctions.LoginUserID;
			productRate.FK_ProductID = applyProductRate.FK_ProductID;
			productRate.FK_BatchID = applyProductRate.FK_BatchID;
			productRate.FK_RateID = applyProductRate.FK_RateID;
			productRate.FK_UnitID = applyProductRate.FK_UnitID;
			productRate.PurchaseRate = applyProductRate.NewPurchaseRate.ToDecimal();
			productRate.SalesRate = applyProductRate.NewSalesRate.ToDecimal();
			productRate.MRPRate = applyProductRate.NewMRPRate;
			productRate.MinimumSalesRate = applyProductRate.NewMinimumSalesRate.ToDecimal();
			productRate.UserType1 = applyProductRate.UserType1;
			productRate.UserType2 = applyProductRate.UserType2;
			productRate.UserType3 = applyProductRate.UserType3;
			productRate.UserType4 = applyProductRate.UserType4;
			productRate.isDefault = true;
		}
		private void LoadBatches(DataGridViewRow currentRow, int productID)
		{
			List<ProductBatch> entProductBatches = db.ProductBatches.Where(x => x.FK_ProductID == productID).ToList();
			ProductBatch pbatch = new ProductBatch();
			pbatch.BatchCode = "";
			pbatch.id = 0;
			pbatch.BatchName = GlobalFunctions.strDefaultCaption;
			pbatch.FK_ProductID = productID;
			entProductBatches.Add(pbatch);
			DataGridViewComboBoxCell _Batchcell = (currentRow.Cells[Col_Batch.Index] as DataGridViewComboBoxCell);
			_Batchcell.DataSource = entProductBatches; _Batchcell.DisplayMember = "BatchName"; _Batchcell.ValueMember = "id";
		}
		private void LoadUnits(DataGridViewRow currentRow, int productID)
		{
			List<ProductUnit> entProductUnits = db.ProductUnits.Where(x => x.FK_ProductID == productID).ToList();
			DataGridViewComboBoxCell _UnitCell = (currentRow.Cells[Col_Unit.Index] as DataGridViewComboBoxCell);
			_UnitCell.DataSource = entProductUnits; _UnitCell.DisplayMember = "Name"; _UnitCell.ValueMember = "id";
		}
		private void LoadUserType1(DataGridViewRow _CurrentRow, int _ProductID)
		{
			List<UserType> entUserType1 = db.ProductRates.Where(x => x.FK_ProductID == _ProductID && x.UserType1 != null).Select(x => x.UserType1).Distinct().Select(x => new UserType { Name = x }).ToList();
			DataGridViewComboBoxCell _UserType1Cell = (_CurrentRow.Cells[Col_UserType1.Index] as DataGridViewComboBoxCell);
			_UserType1Cell.DataSource = entUserType1; _UserType1Cell.DisplayMember = "Name"; _UserType1Cell.ValueMember = "Name";
		}
		private void LoadUserType2(DataGridViewRow _CurrentRow, int _ProductID)
		{
			List<UserType> entUserType2 = db.ProductRates.Where(x => x.FK_ProductID == _ProductID && x.UserType1 != null).Select(x => x.UserType2).Distinct().Select(x => new UserType { Name = x }).ToList();
			DataGridViewComboBoxCell _UserType2Cell = (_CurrentRow.Cells[Col_UserType2.Index] as DataGridViewComboBoxCell);
			_UserType2Cell.DataSource = entUserType2; _UserType2Cell.DisplayMember = "Name"; _UserType2Cell.ValueMember = "Name";
		}
		private void LoadUserType3(DataGridViewRow _CurrentRow, int _ProductID)
		{
			List<UserType> entUserType3 = db.ProductRates.Where(x => x.FK_ProductID == _ProductID && x.UserType3 != null).Select(x => x.UserType3).Distinct().Select(x => new UserType { Name = x }).ToList();
			DataGridViewComboBoxCell _UserType3Cell = (_CurrentRow.Cells[Col_UserType3.Index] as DataGridViewComboBoxCell);
			_UserType3Cell.DataSource = entUserType3; _UserType3Cell.DisplayMember = "Name"; _UserType3Cell.ValueMember = "Name";

		}
		private void LoadUserType4(DataGridViewRow _CurrentRow, int _ProductID)
		{
			List<UserType> entUserType4 = db.ProductRates.Where(x => x.FK_ProductID == _ProductID && x.UserType4 != null).Select(x => x.UserType4).Distinct().Select(x => new UserType { Name = x }).ToList();
			DataGridViewComboBoxCell _UserType4Cell = (_CurrentRow.Cells[Col_UserType4.Index] as DataGridViewComboBoxCell);
			_UserType4Cell.DataSource = entUserType4; _UserType4Cell.DisplayMember = "Name"; _UserType4Cell.ValueMember = "Name";
		}
		private void LoadGridCombosRowWise(DataGridViewRow currentRow, int productID)
		{
			LoadBatches(currentRow, productID);
			LoadUnits(currentRow, productID);
			LoadUserType1(currentRow, productID);
			LoadUserType2(currentRow, productID);
			LoadUserType3(currentRow, productID);
			LoadUserType4(currentRow, productID);			
		}
	#endregion
	#region Grid Events        
        private void dgMain_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }
		private void dgMain_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
		{
			//Block editing of frozen fields of existing productrates
			if(dgMain.CurrentCell.OwningColumn.Frozen)
			{
				ApplyProductRate entRate = (ApplyProductRate)dgMain.CurrentRow.DataBoundItem;

				if(entRate != null && !IsNewRecord(entRate))
				{
					dgMain.EndEdit();
					return;
				}
			}
			if(e.Control is DataGridViewComboBoxEditingControl)
			{
				DataGridViewComboBoxEditingControl cb = (DataGridViewComboBoxEditingControl)e.Control;
				if(cb != null)
				{
					cb.DropDownStyle = ComboBoxStyle.DropDownList;
					cb.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
					cb.SelectedIndex = -1;
					cb.Focus();
				}

			}
			else if(e.Control is DataGridViewTextBoxEditingControl)
			{
				DataGridViewTextBoxEditingControl txt = (DataGridViewTextBoxEditingControl)e.Control;
				txt.KeyUp -= new KeyEventHandler(txt_KeyUp);
				txt.KeyUp += new KeyEventHandler(txt_KeyUp);
			}
		}

		void txt_KeyUp(object sender, KeyEventArgs e)
		{
			if(dgMain.CurrentCell.OwningColumn.Name == Col_ProductName.Name)
			{
				if(e.KeyCode == Keys.Return) { return; }
				if(e.KeyCode == Keys.Escape) { return; }
				e.Handled = true;
				ItemSearchView frm = new ItemSearchView(((char)e.KeyValue).ToString());
				if(frm.ShowDialog() == DialogResult.OK)
				{
					ApplyProductRate appProdRate = (ApplyProductRate)dgMain.CurrentRow.DataBoundItem;
					if(appProdRate != null)
					{
						appProdRate.FK_ProductID = frm.selectedProductID;
						appProdRate.ProductName = frm.selectedProductName;
						appProdRate.ProductCode = frm.selectedProductCode;
						LoadGridCombosRowWise(dgMain.CurrentRow, frm.selectedProductID);						
					}
					dgMain.MoveForward();
				}
			}
		}

		
	#endregion
	#region Framework Events
        private void ApplyRates_atInitialise()
        {
			
            PopulateUserTypeCaption();
			LoadSettings();
			ApplyGridStyle();
			_onLoad = false;
			PopulateGrid();

        }

        private bool ApplyRates_atValidate(object source)
        {
            //Check for duplicate entries (Only new records need to check,frozen columns of older records cannot edit.)
			ApplyProductRate applyRate;
			foreach(DataGridViewRow  dr in dgMain.Rows)
			{
				dr.ErrorText = "";
				applyRate = (ApplyProductRate)dr.DataBoundItem;
				if(applyRate != null)
				{
					if(IsNewRecord(applyRate))
					{
						if(db.ProductRates.Where(x =>
							x.FK_ProductID == applyRate.FK_ProductID &&
							(x.FK_BatchID == null && applyRate.FK_BatchID == null || x.FK_BatchID == applyRate.FK_BatchID) &&
							(x.FK_RateID == null && applyRate.FK_RateID == null || x.FK_RateID == applyRate.FK_RateID) &&
							(x.FK_UnitID == null && applyRate.FK_UnitID == null || x.FK_UnitID == applyRate.FK_UnitID) &&
							(x.UserType1 == null && applyRate.UserType1 == null || x.UserType1 == applyRate.UserType1) &&
							(x.UserType2 == null && applyRate.UserType2 == null || x.UserType2 == applyRate.UserType2) &&
							(x.UserType3 == null && applyRate.UserType3 == null || x.UserType3 == applyRate.UserType3) &&
							(x.UserType4 == null && applyRate.UserType4 == null || x.UserType4 == applyRate.UserType4)
							).Count() > 0)
						{
							dr.ErrorText = MessageKeys.MsgRateIsAlreadySetForThisConfiguration;
							return false;
						}
					}
				}
			}
            return true;
        }

        private bool ApplyRates_atOkClick(object source, OKClickEventArgs e)
        {
            
			foreach (ApplyProductRate applyProductRate in entApplyProductRates)
            {
				ProductRates productRate;
				if(!IsNewRecord(applyProductRate))
				{
					productRate = entProductRates.Where(x => x.id == applyProductRate.id).SingleOrDefault();
					if(productRate != null)
					{
						SetProductRateObjectFromApplyProductRate(applyProductRate, productRate);
						db.ObjectStateManager.ChangeObjectState(productRate, EntityState.Modified);
					}
				}
				else
				{
					productRate = new ProductRates();
					SetProductRateObjectFromApplyProductRate(applyProductRate, productRate);
					db.ProductRates.AddObject(productRate);
				}
								
				
            }
			db.SaveChanges();
            return true;
        }
	#endregion
	#region Control Events
		
		
		
		

		

		

		

		
	#endregion


    }
}
