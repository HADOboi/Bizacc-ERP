using atACC.ADM.Masters;
using atACC.Common;
using atACC.Common.SubForms;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCFramework;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.ReportBases;
using atACCFramework.UserControls;
using atACCORM;
using LocalORM;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace atACC.ANI.Masters
{
    public partial class ProductView : SearchFormBase2
    {
	    #region Constructor
        public ProductView()
        {
            InitializeComponent();
            iContextID = (int)EnContextID.ANI_Product;
			db = atContext.CreateContext();
			objLib = new CommonLibClasses();
			aniHelper = new ANIHelper();
            sqlhelper = new SqlHelper();
            m_TreeFont = new System.Drawing.Font("Open Sans", 10, FontStyle.Regular);
            if (GlobalFunctions.blnIntegratePRSCartMobileApp)
            {
                cmbfamily.Visible = true;
                lblfamilycap.Visible = true;
                PopulateFamily();
            }
            else
            {
                cmbfamily.Visible = false;
                lblfamilycap.Visible = false;
            }
            HideTreeView(Properties.Settings.Default.HideTreeView);
            lblWeight.Visible = txtWeight.Visible = GlobalFunctions.blnEnableSalesPacking;
            pnlPersonalInfo.Visible = GlobalFunctions.blnManpowerSupplyManagement;
            AddAdditionalTabButtons();


        }
        public ProductView(string _sPcode,string _sPname) : this()
        {
            isDialogMode = true;
            spcode = _sPcode;
            spname = _sPname;            
        }
	    #endregion

        #region Public Properties
        public int SelectedProductID { get; set; }
        #endregion

        #region Private Variable
        bool isDialogMode = false;
        string spcode, spname;
		TreeNode m_GroupNode;
		TreeNode m_OldGroupNode;
        int iLastProductGroup;
		Font m_TreeFont ;
        List<TabPage> tabPages;
        Product m_Product;
        ProductVRL m_ProductVRL;
        ProductRates m_DefaultProductRate;
	    ProductRates m_BaseUnitProductRate;
        ProductRates m_UnitProductRate1;
        ProductRates m_UnitProductRate2;
        ProductRates m_UnitProductRate3;
        ProductRates m_UnitProductRate4;
        ProductRates m_MultiRate1;
        ProductRates m_MultiRate2;
        ProductRates m_MultiRate3;
        ProductRates m_MultiRate4;
        ProductRates m_MultiRate5;
        ProductRates m_BaseUnitMultiRate1;
        ProductRates m_BaseUnitMultiRate2;
        ProductRates m_BaseUnitMultiRate3;
        ProductRates m_BaseUnitMultiRate4;
        ProductRates m_BaseUnitMultiRate5;
        List<ProductRates> m_ProductRates;
        ProductUnit m_ProductBaseUnit;
        ProductUnit m_AdditionalUnit1;
        ProductUnit m_AdditionalUnit2;
        ProductUnit m_AdditionalUnit3;
        ProductUnit m_AdditionalUnit4;
        ProductSlab m_SlabPurchaseDiscount;
        ProductSlab m_SlabSalesDiscount;
        ProductSlab m_SlabPurchaseExciseDuty;
        ProductSlab m_SlabSalesExciseDuty;
        ProductSlab m_SlabPurchaseTax1;
        ProductSlab m_SlabSalesTax1;
        ProductSlab m_SlabPurchaseTax2;
        ProductSlab m_SlabSalesTax2;
        ProductSlab m_SlabPurchaseTax3;
        ProductSlab m_SlabSalesTax3;
        ProductSlab m_SlabPurchaseAddlTax; 
        ProductSlab m_SlabSalesAddlTax;
        ProductSlab m_SlabPurchaseVAT;
        ProductSlab m_SlabSalesVAT;
        ProductSlab m_SlabPurchaseGST;
        ProductSlab m_SlabSalesGST;
		ProductOpeningStock m_ProductOpeningStock;
        DataTable m_ProductSupplierMapps;
        ANIHelper aniHelper;
        SqlHelper sqlhelper;

        string m_NumberFormat;
        int m_UserFieldCount;
        atACCContextEntities db;
        CommonLibClasses objLib;
        ToolTip tooltip;
        List<MasterValue> entWeighMethods;
        List<Branch> m_StockLevel;
        List<DepotStockLevel> m_DepotStockLevels;
        List<DepotStockLevel> m_OldDepotStockLevels;
        List<ProductUnit> m_Units;
        List<ProductUnit> m_OldUnits;
        List<ProfileWorkDTL> m_ProfileWorkDTLs;
        List<ProfileWorkDTL> m_OldProfileWorkDTLs;
        List<ProfileSkillDTL> m_ProfileSkillDTLs;
        List<ProfileSkillDTL> m_OldProfileSkillDTLs;
        List<ProductMultiCode> m_MultiCodes;
        List<ProductMultiCode> m_OldMultiCodes;
        List<Slab> entVATSlabs;
        Button btnMultiCode;
        VoucherHDR entVoucherHdr;
        private const string OPERATORS = "+-/*.,";
        bool onLoad = true;
        bool loadingGroup;
        int iDefaultDepo;
        int iDefaultPurchaseVATSlab;
        int iDefaultSalesVATSlab;
        #endregion

        #region Private Methods
        private void PostVoucher()
		{						
			bool blnNewRecord;
			if(NewRecord)
			{
				entVoucherHdr = new VoucherHDR();				
				blnNewRecord = true;
			}
			else
			{
				if((m_ProductOpeningStock.FK_VoucherHDRID ?? 0) != 0)
				{
					entVoucherHdr = db.VoucherHDRs.Where(x => x.id == m_ProductOpeningStock.FK_VoucherHDRID).SingleOrDefault();
					blnNewRecord = false;
				}
				else
				{
					entVoucherHdr = new VoucherHDR();
					blnNewRecord = true;
				}
			}
			List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
			decimal dcmGrandTotal = txtOpenStockQty.Value * txtOpenStockRate.Value;
			// VoucherHdr Entry
			aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtpOpenStockDate.Value
				, GlobalFunctions.CompanyCurrencyID, dcmGrandTotal, txtCode.Text, "OSP");
			aniHelper.AddVoucherDtl(entVoucherDtls, 0, GlobalFunctions.accOpeningStock, "Opening Stock Product", 1, (dcmGrandTotal), dcmGrandTotal,"","");
			aniHelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db, true,null);
	
		}
        private decimal CalcInclRate(Slab slab, decimal rate)
        {
            return rate * (100 + (slab.Value ?? 0)) / 100;
        }
        private decimal CalcExclRate(Slab slab, decimal rate)
        {
            return rate * 100 / (100 + (slab.Value ?? 0));
        }
        private void SwitchRateTextBoxes(TextBoxExt txt1, TextBoxExt txt2, bool isInclusive)
        {
            if(isInclusive && txt1.TabIndex < txt2.TabIndex || 
                !isInclusive && txt1.TabIndex > txt2.TabIndex)
            {
                int tempIndex = txt1.TabIndex;
                int tempLeft = txt1.Left;

                txt1.TabIndex = txt2.TabIndex;
                txt1.Left = txt2.Left;
                txt2.TabIndex = tempIndex;
                txt2.Left = tempLeft;
            }
        }
        private Button NewTabButton(string text)
        {
            Button button = new Button
            {
                Text = "  " + text,
                Font = btnProductRates.Font,
                FlatStyle = btnProductRates.FlatStyle,
                ForeColor = btnProductRates.ForeColor,
                BackColor = btnProductRates.BackColor,
                Size = btnProductRates.Size,
                TextAlign = btnProductRates.TextAlign
            };
            button.FlatAppearance.BorderSize = 0;
            return button;
        }
        private void AddAdditionalTabButtons()
        {
            // Multi code
            if (GlobalFunctions.blnMulticode)
            {
                btnMultiCode = NewTabButton("Multicode");
                btnMultiCode.Click += (s, e) =>
                {
                    tabProducts.SelectedTab = tabMultiCode;
                    SelectButton(btnMultiCode);
                    dgMultiCode.Focus();
                };
                flowLayoutPanel.Controls.Add(btnMultiCode);
            }
        }
		private void ClearAll()
		{
			ClearForm();
			ClearEntities();
			DisableSlabsBasedonsettings();
			DisableUnitPurchaseSalesRatesBasedOnSettings();
			rbtActive.Checked = true;

            if (tabProducts.SelectedTab != tabProductRates)
			{
				tabProducts.SelectedTab = tabProductRates;
				SelectButtonProductRates();
			}
            
            BindGrid();
            BindUnitGrid();
            if (GlobalFunctions.blnManpowerSupplyManagement)
            {
                BindProfileWorkDTLGrid();
                BindProfileSkillDTLs();
            }
            if (GlobalFunctions.blnSupplierProduct)
            {
                ShowProductSupplier();
                BindSupplierGrid();
            }
            BindMultiCodeGrid();
		}
        
		private void ClearEntities()
		{
            try
            {
                m_Product = null;
				m_GroupNode = null;
				m_OldGroupNode = null;
                m_DefaultProductRate = null;
                m_BaseUnitProductRate = null;
                m_UnitProductRate1 = null;
                m_UnitProductRate2 = null;
                m_UnitProductRate3 = null;
                m_UnitProductRate4 = null;
                m_MultiRate1 = null;
                m_MultiRate2 = null;
                m_MultiRate3 = null;
                m_MultiRate4 = null;
                m_MultiRate5 = null;
                m_BaseUnitMultiRate1 = null;
                m_BaseUnitMultiRate2 = null;
                m_BaseUnitMultiRate3 = null;
                m_BaseUnitMultiRate4 = null;
                m_BaseUnitMultiRate5 = null;
                m_ProductBaseUnit = null;
                m_AdditionalUnit1 = null;
                m_AdditionalUnit2 = null;
                m_AdditionalUnit3 = null;
                m_AdditionalUnit4 = null;
                m_ProductVRL = null;
                m_SlabPurchaseDiscount = null;
                m_SlabSalesDiscount = null;
                m_SlabPurchaseExciseDuty = null;
                m_SlabSalesExciseDuty = null;
                m_SlabPurchaseTax1 = null;
                m_SlabSalesTax1 = null;
                m_SlabPurchaseTax2 = null;
                m_SlabSalesTax2 = null;
                m_SlabPurchaseTax3 = null;
                m_SlabSalesTax3 = null;
                m_SlabPurchaseAddlTax = null;
                m_SlabSalesAddlTax = null;
                m_SlabPurchaseVAT = null;
                m_SlabSalesVAT = null;
                m_SlabPurchaseGST = null;
                m_SlabSalesGST = null;
				m_ProductOpeningStock = null;
                m_StockLevel = null;
                m_DepotStockLevels = new List<DepotStockLevel>();
                m_OldDepotStockLevels = new List<DepotStockLevel>();
                m_ProfileWorkDTLs = new List<ProfileWorkDTL>();
                m_OldProfileWorkDTLs = new List<ProfileWorkDTL>();
                m_ProfileSkillDTLs = new List<ProfileSkillDTL>();
                m_OldProfileSkillDTLs = new List<ProfileSkillDTL>();
                m_MultiCodes = m_OldMultiCodes = new List<ProductMultiCode>();
                m_Units = new List<ProductUnit>();
                m_OldUnits = new List<ProductUnit>();
                m_ProductSupplierMapps = new DataTable();
                entVoucherHdr = new VoucherHDR();
            }
            catch (Exception)
            {
                throw;
            }
		}
        private void fnShowTabPagesBasedOnSettings()
        {
            try
            {
                btnProductRates.Visible = true;
                btnUnit.Visible = false;
                btnMultiRates.Visible = false;
                btnSlabs.Visible = false;
                btnUserFields.Visible = true;
                btnOpeningStock.Visible = false;
                btnDeptStockLevel.Visible = false;
                btnSuppliers.Visible = false;
                btnPassportDetails.Visible = false;
                btnSkill.Visible = false;
                btnWork.Visible = false;
                btnImage.Visible = true;

                tabPages = new List<TabPage>();
                foreach (TabPage tbp in tabProducts.TabPages)
                {
                    tabPages.Add(tbp);
                }
                tabProducts.TabPages.Clear();
                TabPage tbprate = tabPages.Where(x => x.Name == tabProductRates.Name).Single();
                TabPage tbUnit = tabPages.Where(x => x.Name == tabUnits.Name).Single();
                TabPage tbMultirate = tabPages.Where(x => x.Name == tabMultiRate.Name).Single();
                TabPage tbSlab = tabPages.Where(x => x.Name == tabSlabs.Name).Single();
                TabPage tbUserField = tabPages.Where(x => x.Name == tabUserFields.Name).Single();
				TabPage tbOpeningStock = tabPages.Where(x => x.Name == tabOpeningStock.Name).Single();
                TabPage tbStockLevel = tabPages.Where(x => x.Name == tabStockLevel.Name).Single();
                TabPage tbSupplier = tabPages.Where(x => x.Name == tabSupplier.Name).Single();
                TabPage tbPassport = tabPages.Where(x => x.Name == tabPassport.Name).Single();
                TabPage tbWork = tabPages.Where(x => x.Name == tabWork.Name).Single();
                TabPage tbImage = tabPages.Where(x => x.Name == tabImage.Name).Single();
                TabPage tbMultiCode = tabPages.Where(x => x.Name == tabMultiCode.Name).Single();
                tabProducts.TabPages.Add(tbprate);
                if (GlobalFunctions.blnManpowerSupplyManagement)
                {
                    btnPassportDetails.Visible = true;
                    tabProducts.TabPages.Add(tbPassport);

                    btnWork.Visible = true;
                    tabProducts.TabPages.Add(tbWork);

                    btnSkill.Visible = true;
                    tabProducts.TabPages.Add(tabSkill);
                }
                else
                {
                    if (GlobalFunctions.GetANISettings((int)ENANISettings.Unit))
                    {
                        btnUnit.Visible = true;
                        tabProducts.TabPages.Add(tbUnit);
                    }
                    if (GlobalFunctions.GetANISettings((int)ENANISettings.MultiRate))
                    {
                        tabProducts.TabPages.Add(tbMultirate);
                        btnMultiRates.Visible = true;
                    }
                }
                if ((GlobalFunctions.GetANISettings((int)ENANISettings.EnableSlabDiscount))
                    || (GlobalFunctions.GetANISettings((int)ENANISettings.EnableExciseDuty))
                    || (GlobalFunctions.GetANISettings((int)ENANISettings.EnableTAX1))
                    || (GlobalFunctions.GetANISettings((int)ENANISettings.EnableTAX2))
                    || (GlobalFunctions.GetANISettings((int)ENANISettings.EnableTAX3))
                    || (GlobalFunctions.GetANISettings((int)ENANISettings.EnableAdditionalDiscount))
                    || (GlobalFunctions.GetANISettings((int)ENANISettings.EnableVAT))
                    || (GlobalFunctions.GetANISettings((int)ENANISettings.EnableGST))
                    )
                {
                    tabProducts.TabPages.Add(tbSlab);
                    btnSlabs.Visible = true;
                }
                tabProducts.TabPages.Add(tbUserField);
				if(GlobalFunctions.GetANISettings((int)ENANISettings.OpeningStockinProductCreation))
				{
					tabProducts.TabPages.Add(tbOpeningStock);
					btnOpeningStock.Visible = true;
					lblOpenStockUnit.Visible = cmbOpenStockUnit.Visible = btnUnit.Visible;
					lblOpenMultirate.Visible = cmbOpenStockMultirate.Visible = btnMultiRates.Visible;
					lblOpenStockUserType1.Visible = txtOpenStockUserType1.Visible = GlobalFunctions.blnUserType1;
					lblOpenStockUserType2.Visible = txtOpenStockUserType2.Visible = GlobalFunctions.blnUserType2;
					lblOpenStockUserType3.Visible = txtOpenStockUserType3.Visible = GlobalFunctions.blnUserType3;
					lblOpenStockUserType4.Visible = txtOpenStockUserType4.Visible = GlobalFunctions.blnUserType4;
				}
                if (GlobalFunctions.blnDepoWiseStockLevel)
                {
                    tabProducts.TabPages.Add(tbStockLevel);
                    btnDeptStockLevel.Visible = true;
                }
                if (GlobalFunctions.blnSupplierProduct)
                {
                    tabProducts.TabPages.Add(tbSupplier);
                    btnSuppliers.Visible = true;
                }
                tabProducts.TabPages.Add(tbImage);
                tabProducts.TabPages.Add(tbMultiCode);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateSkills()
        {
            pnlSkills.Controls.Clear();
            List<MasterValue> skills = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.ProfileSkills).ToList();
            foreach (MasterValue item in skills)
            {
                CheckBox chk = new CheckBox
                {
                    Text = item.Name,
                    Tag = item.id
                };
                pnlSkills.Controls.Add(chk);
            }
        }
        private void CalcProfitAmountFromPerc()
        {
            try
            {
                txtProfitAmount.Value = txtPurchaseRate.Value * txtProfitPerc.Value / 100;
                txtSalesRate.Value = txtPurchaseRate.Value + txtProfitAmount.Value;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CalcProfitPercFromAmount()
        {
            try
            {
                if (txtPurchaseRate.Value > 0)
                {
                    txtProfitPerc.Value = txtProfitAmount.Value / txtPurchaseRate.Value * 100;
                }
                else
                {
                    txtProfitPerc.Value = 0;
                }
                txtSalesRate.Value = txtPurchaseRate.Value + txtProfitAmount.Value;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CalcProfitAmountfromSaleRate()
        {
            try
            {
                if (txtPurchaseRate.Value != 0)
                {
                    txtProfitAmount.Value = (txtSalesRate.Value - txtPurchaseRate.Value);
                    txtProfitPerc.Value = ((txtProfitAmount.Value * 100) / txtPurchaseRate.Value);
                }
                else
                {
                    txtProfitAmount.Value = 0;
                    txtProfitPerc.Value = 0;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void DisableUnitPurchaseSalesRatesBasedOnSettings()
        {
            try
            {
                if (!GlobalFunctions.blnUnitWiseRate)
                {
                    txtPurRate1.Enabled = txtPurRate2.Enabled = txtPurRate3.Enabled = txtPurRate4.Enabled = false;
                    txtSalesRate1.Enabled = txtSalesRate2.Enabled = txtSalesRate3.Enabled = txtSalesRate4.Enabled = false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void BlockProductUnitEditOption()
        {
            DataSet ds = new DataSet();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("ProductID", m_Product.id));
            SqlHelper sqlh = new SqlHelper();
            ds = sqlh.ExecuteProcedure("SPProductTransactionExists", sqlParameters);
            if(ds.Tables[0].Rows.Count>0)
            {
                if (txtBaseUnit.Text != string.Empty)
                {
                    txtBaseUnit.Enabled = false;
                }
                if (txtUnit1.Text != string.Empty)
                {
                    txtUnit1.Enabled = txtRevCF1.Enabled = txtCF1.Enabled = false;
                }
                if (txtUnit2.Text != string.Empty)
                {
                    txtUnit2.Enabled = txtRevCF2.Enabled = txtCF2.Enabled  = false;
                }
                if (txtUnit3.Text != string.Empty)
                {
                    txtUnit3.Enabled = txtRevCF3.Enabled = txtCF3.Enabled = false;
                }
                if (txtUnit4.Text != string.Empty)
                {
                    txtUnit4.Enabled = txtRevCF4.Enabled = txtCF4.Enabled  = false;
                }
            }
        }
        private void CalculateInitialAddlnUnitPurchaseAndSalesRatesUnitwise()
        {
            if (GlobalFunctions.blnUnitWiseRate)
            {
                txtPurRate1.Value = txtPurRate1.Value == 0 ? (txtPurchaseRate.Value * txtCF1.Value) : txtPurRate1.Value;
                txtPurRate2.Value = txtPurRate2.Value == 0 ? (txtPurchaseRate.Value * txtCF2.Value) : txtPurRate2.Value;
                txtPurRate3.Value = txtPurRate3.Value == 0 ? (txtPurchaseRate.Value * txtCF3.Value) : txtPurRate3.Value;
                txtPurRate4.Value = txtPurRate4.Value == 0 ? (txtPurchaseRate.Value * txtCF4.Value) : txtPurRate4.Value;

                txtSalesRate1.Value = txtSalesRate1.Value == 0 ? (txtSalesRate.Value * txtCF1.Value) : txtSalesRate1.Value;
                txtSalesRate2.Value = txtSalesRate2.Value == 0 ? (txtSalesRate.Value * txtCF2.Value) : txtSalesRate2.Value;
                txtSalesRate3.Value = txtSalesRate3.Value == 0 ? (txtSalesRate.Value * txtCF3.Value) : txtSalesRate3.Value;
                txtSalesRate4.Value = txtSalesRate4.Value == 0 ? (txtSalesRate.Value * txtCF4.Value) : txtSalesRate4.Value;

            }
        }
        private void CalculateAddlnUnitPurchaseAndSalesRates()
        {
            try
            {
                UpdateUnitCaptions();
                if (!GlobalFunctions.blnUnitWiseRate)
                {
                    txtPurRate1.Value = txtPurchaseRate.Value * txtCF1.Value;
                    txtPurRate2.Value = txtPurchaseRate.Value * txtCF2.Value;
                    txtPurRate3.Value = txtPurchaseRate.Value * txtCF3.Value;
                    txtPurRate4.Value = txtPurchaseRate.Value * txtCF4.Value;
                    txtSalesRate1.Value = txtSalesRate.Value * txtCF1.Value;
                    txtSalesRate2.Value = txtSalesRate.Value * txtCF2.Value;
                    txtSalesRate3.Value = txtSalesRate.Value * txtCF3.Value;
                    txtSalesRate4.Value = txtSalesRate.Value * txtCF4.Value;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void UpdateUnitCaptions()
        {
            lblRevCF.Text = "Unit / " + txtBaseUnit.Text;
            lblCF.Text = txtBaseUnit.Text + " / Unit";
            lblUnitDesc1.Text = GetUnitDesc(txtUnit1, txtRevCF1, txtCF1);
            lblUnitDesc2.Text = GetUnitDesc(txtUnit2, txtRevCF2, txtCF2);
            lblUnitDesc3.Text = GetUnitDesc(txtUnit3, txtRevCF3, txtCF3);
            lblUnitDesc4.Text = GetUnitDesc(txtUnit4, txtRevCF4, txtCF4);
        }
        private string GetUnitDesc(TextBoxExt txtUnit, TextBoxExt txtRevCF, TextBoxExt txtCF)
        {
            return txtRevCF.Value >= 1
                ? GetIntOrDecFormat(txtRevCF.Value) + " " + txtUnit.Text + " = 1 " + txtBaseUnit.Text
                : (txtCF.Value > 1 
                    ? "1 " + txtUnit.Text + " = " + GetIntOrDecFormat(txtCF.Value) + " " + txtBaseUnit.Text
                    : "---");
        }
        private string GetIntOrDecFormat(decimal value)
        {
            if (value % 1 == 0)
                return value.ToString("0");
            else
                return value.ToString("0.00");
        }
        private void FillDefaultUnitAndOpenStkUnitCombos()
        {
            try
            {
                int? iCurrentPurchaseUnit = null;
                int? iCurrentSalesUnit = null;
				int? iCurrentReportUnit1 = null;
				int? iCurrentReportUnit2 = null;
                int? iCurrentOtherUnit1 = null;
                int? iCurrentOtherUnit2 = null;
                int? iCurrentOpenStkUnit = null;
                DataTable dtUnits = new DataTable();
                dtUnits.Columns.Add("id");
                dtUnits.Columns.Add("unit");
                if (txtBaseUnit.Text.Trim() != "")
                {
                    dtUnits.Rows.Add(m_ProductBaseUnit == null ? 0 : m_ProductBaseUnit.id, txtBaseUnit.Text);
                }
                if (txtUnit1.Text.Trim() != "" && txtCF1.Value != 0 && txtRevCF1.Value != 0)
                {
                    dtUnits.Rows.Add(m_AdditionalUnit1 == null ? -1 : m_AdditionalUnit1.id, txtUnit1.Text);
                }
                if (txtUnit2.Text.Trim() != "" && txtCF2.Value != 0 && txtRevCF2.Value != 0)
                {
                    dtUnits.Rows.Add(m_AdditionalUnit2 == null ? -2 : m_AdditionalUnit2.id, txtUnit2.Text);
                }
                if (txtUnit3.Text.Trim() != "" && txtCF3.Value != 0 && txtRevCF3.Value != 0)
                {
                    dtUnits.Rows.Add(m_AdditionalUnit3 == null ? -3 : m_AdditionalUnit3.id, txtUnit3.Text);
                }
                if (txtUnit4.Text.Trim() != "" && txtCF4.Value != 0 && txtRevCF4.Value != 0)
                {
                    dtUnits.Rows.Add(m_AdditionalUnit4 == null ? -4 : m_AdditionalUnit4.id, txtUnit4.Text);
                }
                cmbPurchaseUnit.ValueMember = cmbSalesUnit.ValueMember =  "id";
                cmbPurchaseUnit.DisplayMember = cmbSalesUnit.DisplayMember =  "unit";
				cmbReportUnit1.ValueMember = cmbReportUnit2.ValueMember = cmbOpenStockUnit.ValueMember = 
                    cmbOtherUnit1.ValueMember = cmbOtherUnit2.ValueMember = cmbPurchaseUnit.ValueMember;
				cmbReportUnit1.DisplayMember = cmbReportUnit2.DisplayMember = cmbOpenStockUnit.DisplayMember = 
                    cmbOtherUnit1.DisplayMember = cmbOtherUnit2.DisplayMember = cmbPurchaseUnit.DisplayMember;

                if (cmbPurchaseUnit.SelectedValue != null)
                {
                    iCurrentPurchaseUnit = cmbPurchaseUnit.SelectedValue.ToInt32();  //To reselect currentl item
                }
                if (cmbSalesUnit.SelectedValue != null)
                {
                    iCurrentSalesUnit = cmbSalesUnit.SelectedValue.ToInt32();  //To reselect currentl item
                }
				if(cmbReportUnit1.SelectedValue != null)
				{
					iCurrentReportUnit1 = cmbReportUnit1.SelectedValue.ToInt32();  //To reselect currentl item
				}
				if(cmbReportUnit2.SelectedValue != null)
				{
					iCurrentReportUnit2 = cmbReportUnit2.SelectedValue.ToInt32();  //To reselect currentl item
				}
                if (cmbOtherUnit1.SelectedValue != null)
                {
                    iCurrentOtherUnit1 = cmbOtherUnit1.SelectedValue.ToInt32();  //To reselect currentl item
                }
                if (cmbOtherUnit2.SelectedValue != null)
                {
                    iCurrentOtherUnit2 = cmbOtherUnit2.SelectedValue.ToInt32();  //To reselect currentl item
                }
                if (cmbOpenStockUnit.SelectedValue != null)
				{
					iCurrentOpenStkUnit = cmbOpenStockUnit.SelectedValue.ToInt32();  //To reselect currentl item
				}
                cmbPurchaseUnit.DataSource = dtUnits;
                cmbSalesUnit.DataSource = dtUnits.Copy();
				cmbReportUnit1.DataSource = dtUnits.Copy();
				cmbReportUnit2.DataSource = dtUnits.Copy();
                cmbOtherUnit1.DataSource = dtUnits.Copy();
                cmbOtherUnit2.DataSource = dtUnits.Copy();
                cmbOpenStockUnit.DataSource = dtUnits.Copy();

                if (iCurrentPurchaseUnit != null)
                {
                    cmbPurchaseUnit.SelectedValue = iCurrentPurchaseUnit;
                }
                if (iCurrentSalesUnit != null)
                {
                    cmbSalesUnit.SelectedValue = iCurrentSalesUnit;
                }
				if(iCurrentReportUnit1 != null)
				{
					cmbReportUnit1.SelectedValue = iCurrentReportUnit1;
				}
				if(iCurrentReportUnit2 != null)
				{
					cmbReportUnit2.SelectedValue = iCurrentReportUnit2;
				}
                if (iCurrentOtherUnit1 != null)
                {
                    cmbOtherUnit1.SelectedValue = iCurrentOtherUnit1;
                }
                if (iCurrentOtherUnit2 != null)
                {
                    cmbOtherUnit2.SelectedValue = iCurrentOtherUnit2;
                }
                if (iCurrentOpenStkUnit != null)
				{
					cmbOpenStockUnit.SelectedValue = iCurrentOpenStkUnit;
				}



            }
            catch (Exception)
            {
                throw;
            }
        }
        private string TransilateArabic(string InputText)
        {
            try
            {
                string surl = "https://translate.googleapis.com/translate_a/single?client=gtx&sl=en&tl=ar&dt=t&q=" + InputText.ToUpper();
                HttpWebRequest webrequest = WebRequest.Create(surl) as HttpWebRequest;
                webrequest.Method = "GET";
                StreamReader responseReader = new StreamReader(webrequest.GetResponse().GetResponseStream());
                string responseData = responseReader.ReadToEnd();
                string[] arr = responseData.Split(',');
                string result = arr[0].Substring(4, arr[0].Length - 5);
                return result;
            }
            catch (Exception)
            {
                return "";
            }
        }
        private string TransilateEnglish(string InputText)
        {
            try
            {
                string surl = "https://translate.googleapis.com/translate_a/single?client=gtx&sl=ar&tl=en&dt=t&q=" + InputText.ToLower();
                HttpWebRequest webrequest = WebRequest.Create(surl) as HttpWebRequest;
                webrequest.Method = "GET";
                StreamReader responseReader = new StreamReader(webrequest.GetResponse().GetResponseStream());
                string responseData = responseReader.ReadToEnd();
                string[] arr = responseData.Split(',');
                string result = arr[0].Substring(4, arr[0].Length - 5);
                return result;
            }
            catch (Exception)
            {
                return "";
            }
        }
        private void DisableSlabsBasedonsettings()
        {
            try
            {
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.EnableSlabDiscount))
                {
                    lblPurDiscount.Enabled = false;
                    lblSalesDiscount.Enabled = false;
                    cmbPurDiscount.Enabled = false;
                    cmbSalesDiscount.Enabled = false;
                }
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.EnableExciseDuty))
                {
                    lblPurExciseDuty.Enabled = false;
                    lblSalesExciseDuty.Enabled = false;
                    cmbPurExciseDuty.Enabled = false;
                    cmbSalesExiceDuty.Enabled = false;
                }
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.EnableTAX1))
                {
                    lblPurTax1.Enabled = false;
                    lblSalesTax1.Enabled = false;
                    cmbPurTax1.Enabled = false;
                    cmbSalesTax1.Enabled = false;
                }
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.EnableTAX2))
                {
                    lblPurTax2.Enabled = false;
                    lblSalesTax2.Enabled = false;
                    cmbPurTax2.Enabled = false;
                    cmbSalesTax2.Enabled = false;
                }
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.EnableTAX3))
                {
                    lblPurTax3.Enabled = false;
                    lblSalesTax3.Enabled = false;
                    cmbPurTax3.Enabled = false;
                    cmbSalesTax3.Enabled = false;
                }
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.EnableAddnlTax))
                {
                    lblPurAdditionalTax.Enabled = false;
                    lblSalesAdditionalTax.Enabled = false;
                    cmbPurAddlTax.Enabled = false;
                    cmbSalesAddlTax.Enabled = false;
                }
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.EnableVAT))
                {
                    lblPurVAT.Visible = false;
                    lblSalesVAT.Visible = false;
                    cmbPurVAT.Visible = false;
                    cmbSalesVAT.Visible = false;

                    
                }
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.EnableGST))
                {
                    lblPurGST.Enabled = false;
                    lblSalesGST.Enabled = false;
                    cmbPurGST.Enabled = false;
                    cmbSalesGST.Enabled = false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
		private void InitEntities()
		{
            try
            {
				//m_Products = db.Products.ToList();
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void PopulateTreeView()
		{
            try
            {
                if (Properties.Settings.Default.HideTreeView) return;
                tvMenu.Nodes.Clear();
				ProductGroup masterGroup = db.ProductGroups.Where(x => x.id == 1).SingleOrDefault();
				if(masterGroup != null)
				{
					TreeNode masterNode = new TreeNode() { Name = "G_" + masterGroup.id, Text = masterGroup.Name, Tag = masterGroup , ForeColor = Color.Red};
					tvMenu.Nodes.Add(masterNode);
					tvMenu.Nodes[0].Nodes.Add("");
					//tvMenu.Nodes[0].Expand();
				}
            }
            catch (Exception)
            {
                throw;
            }
		}
		/// <summary>
		/// Refresh Tree under the current Product Group after Save/Delete
		/// </summary>
		private void UpdateTreeView()
		{
			try
			{
                if (Properties.Settings.Default.HideTreeView) return;
                if (m_GroupNode != null)
                {
                    m_GroupNode.Nodes.Clear();
                    PopulateTreeViewProductGroups(m_GroupNode, ((ProductGroup)m_GroupNode.Tag).id);
                }
                if (m_OldGroupNode != null && m_GroupNode != m_OldGroupNode)
                {
                    m_OldGroupNode.Nodes.Clear();
                    PopulateTreeViewProductGroups(m_OldGroupNode, ((ProductGroup)m_OldGroupNode.Tag).id);
                }
            }
			catch(Exception)
			{
				throw;
			}
		}
		private List<ProductGroup> fnGetProductGroupsUnder(int UnderID)
		{
			try
			{
                if(GlobalFunctions.blnLoginUserWiseProductGroup && !GlobalFunctions.blnIsAdmin
                        && db.LoginUserProductGroupMapps.Any(x => x.FK_UserID == GlobalFunctions.LoginUserID))
                {
                    var res = (from gr in db.ProductGroups
                               join mapp in db.LoginUserProductGroupMapps
                               on gr.id equals mapp.FK_ProductGroupID
                               where gr.FK_Under == UnderID
                               && mapp.FK_UserID == GlobalFunctions.LoginUserID
                               select gr
                               ).ToList();
                    return res;
                }
                else
                {
                    return db.ProductGroups
                      .Where(x => x.FK_Under.Value == UnderID).ToList()
                      .OrderBy(x => x.Name).ToList();
                }
				
			}
			catch(Exception)
			{
				throw;
			}
		}
		private void PopulateTreeViewProductGroups(TreeNode ParentNode, int GroupID)
		{
			try
			{
				foreach(ProductGroup productgroup in fnGetProductGroupsUnder(GroupID))
				{
					TreeNode tnode = new TreeNode(productgroup.Name);
					tnode.Name = "G_" + productgroup.id;
					tnode.Tag = productgroup;					
					tnode.ForeColor = Color.Red;
					tnode.NodeFont = m_TreeFont;
					ParentNode.Nodes.Add(tnode);
					tnode.Nodes.Add("");
				}
				PopulateTreeViewProducts(ParentNode, GroupID);
			}
			catch(Exception)
			{
				throw;
			}
		}
		private void PopulateTreeViewProducts(TreeNode ParentNode, int GroupID)
		{
			try
			{
                List<Product> products;
                if (GlobalFunctions.blnLoginUserWiseProductGroup && !GlobalFunctions.blnIsAdmin
                        && db.LoginUserProductGroupMapps.Any(x => x.FK_UserID == GlobalFunctions.LoginUserID))
                {
                    products = (from pr in db.Products
                                join mapp in db.LoginUserProductGroupMapps
                                on pr.FK_ProductGroupID equals mapp.FK_ProductGroupID
                                where pr.FK_ProductGroupID == GroupID
                                && mapp.FK_UserID == GlobalFunctions.LoginUserID
                                select pr
                                ).ToList();
                }
                else
                {
                    products = db.Products.Where(x => (x.FK_ProductGroupID == GroupID)).ToList();
                }
                foreach (Product Product in products.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .ToList())
				{
					TreeNode tnode = new TreeNode(Product.Name);
					tnode.Text = Product.Name;
					tnode.Name = "P_" + Product.id;
					tnode.Tag = Product;
					tnode.ForeColor = Color.Blue;
					tnode.NodeFont = m_TreeFont;
					ParentNode.Nodes.Add(tnode);
				}
			}
			catch(Exception)
			{
				throw;
			}
		}
		private TreeNode GetGroupTreeNode(int GrpID)
		{
			string nodeName = "G_" + GrpID.ToString();
			TreeNode[] parentNote = tvMenu.Nodes.Find(nodeName, true);
			if(parentNote.Count() > 0)
			{
				return parentNote[0];
			}
			else
			{
				return null;
			}
		}
		private bool IsCodeExist()
		{
            try
            {
                Product product = null;
                if (m_Product == null || NewRecord)
                {
                    product = db.Products.Where(x => x.Code.Trim() == txtCode.Text.Trim()).SingleOrDefault();
                }
                else
                {
                    product = db.Products.Where(x => x.Code.Trim() == txtCode.Text.Trim() && x.id != m_Product.id).SingleOrDefault();
                }
                return product != null;
            }
            catch (Exception)
            {
                throw;
            }
		}
        private void SaveSupplier()
        {
            int iproductid = m_Product.id;
            List<DataRow> selectedRows = m_ProductSupplierMapps.AsEnumerable().Where(x => x["sel"].ToString() == "1").ToList();
            string sql = "delete from TB_ADM_ProductSupplierMapping where FK_ProductID=" + iproductid;
            sqlhelper.ExecuteNonQuery(sql);
            foreach (DataRow drow in selectedRows)
            {
                sql = @"insert into TB_ADM_ProductSupplierMapping(iVersion, cAction, CreatedDate, ModifiedDate, ContextID, LoginUserID, LocationID, FK_ProductID, FK_SupplierID)
                        values(1,'A',GETDATE(),GETDATE()," + (int)EnContextID.ADM_ProductSupplierMappingView + "," + GlobalFunctions.LoginUserID + "," + GlobalFunctions.LoginLocationID;
                sql += "," + iproductid + "," + drow["id"].ToString().ToInt32() + ")";

                sqlhelper.ExecuteNonQuery(sql);
            }
        }
        private void PopulateProductSubGroups()
        {
            int iProductGroupID = cmbProductGroup.SelectedValue.ToInt32();
            List<ProductSubGroup> productSubGroups = db.ProductSubGroups
                .Where(x => x.FK_Under == iProductGroupID)
                .OrderBy(x => x.Name)
                .ToList();
            productSubGroups.Add(new ProductSubGroup { id = 0, Name = MessageKeys.MsgNone });
            cmbProductSubGroup.DataSource = productSubGroups;
            cmbProductSubGroup.DisplayMember = "Name";
            cmbProductSubGroup.ValueMember = "id";
            cmbProductSubGroup.SelectedValue = 0;
        }
        private void PopulateProductCategories()
        {
            int iProductSubGroupID = cmbProductSubGroup.SelectedValue.ToInt32();
            List<ProductCategory> productCategories = db.ProductCategories
                .Where(x => x.FK_Under == iProductSubGroupID)
                .OrderBy(x => x.Name)
                .ToList();
            productCategories.Add(new ProductCategory { id = 0, Name = MessageKeys.MsgNone });
            cmbProductCategory.DataSource = productCategories;
            cmbProductCategory.DisplayMember = "Name";
            cmbProductCategory.ValueMember = "id";
            cmbProductCategory.SelectedValue = 0;
        }
        private void PopulateProductBrands()
        {
            List<MasterValue> productBrands = db.MasterValues
                .Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.ProductBrand)
                .OrderBy(x => x.Name)
                .ToList();
            productBrands.Add(new MasterValue { id = 0, Name = MessageKeys.MsgNone });
            cmbProductBrand.DataSource = productBrands;
            cmbProductBrand.DisplayMember = "Name";
            cmbProductBrand.ValueMember = "id";
            cmbProductBrand.SelectedValue = 0;
        }
        private ContextMenu CreateContextMenu(TreeNode node)
		{
            try
            {
                ContextMenu cm = new ContextMenu();
                if (node.ForeColor == Color.Blue)
                {
                    MenuItem mnuItem = new MenuItem(MessageKeys.MsgEditProduct);
                    mnuItem.Enabled = EditButton.Enabled;
                    mnuItem.Click -= new EventHandler(mnuItemEditProduct_Click);
                    mnuItem.Click += new EventHandler(mnuItemEditProduct_Click);
                    cm.MenuItems.Add(mnuItem);

                    mnuItem = new MenuItem(MessageKeys.MsgDeleteProduct);
                    mnuItem.Click -= new EventHandler(mnuItemDeleteProduct_Click);
                    mnuItem.Click += new EventHandler(mnuItemDeleteProduct_Click);
                    mnuItem.Enabled = DeleteButton.Enabled;
                    cm.MenuItems.Add(mnuItem);
                }
                else
                {
                    MenuItem mnuItem = new MenuItem(MessageKeys.MsgAddProduct);
                    mnuItem.Click -= new EventHandler(mnuItemAddProduct_Click);
                    mnuItem.Click += new EventHandler(mnuItemAddProduct_Click);
                    mnuItem.Tag = node.Tag;  //selected ProductGroup object
                    mnuItem.Enabled = SaveButton.Enabled;
                    cm.MenuItems.Add(mnuItem);

                }
                return cm;
            }
            catch (Exception)
            {
                throw;
            }
		}
		void mnuItemAddProduct_Click(object sender, EventArgs e)
		{
            try
            {
                this.ClearControls();
                ProductGroup pGroup = (ProductGroup)((MenuItem)sender).Tag;
                cmbProductGroup.SelectedValue = pGroup != null ? pGroup.id : 1;
                txtCode.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Product, 0, 0,txtCode.Text);
                txtCode.Focus();
            }
            catch (Exception)
            {
                throw;
            }
		}
		void mnuItemEditProduct_Click(object sender, EventArgs e)
		{
            try
            {
                this.EditClick(null);
            }
            catch (Exception)
            {
                throw;
            }
		}
		void mnuItemDeleteProduct_Click(object sender, EventArgs e)
		{
            try
            {
                this.DeleteClick(null);
            }
            catch (Exception)
            {
                throw;
            }
		}

		//**For Form Design
        private void SelectButton(Button btn)
        {
            foreach (Control item in flowLayoutPanel.Controls)
            {
                if(item == btn)
                {
                    item.BackColor = Color.White;
                    item.ForeColor = Color.FromArgb(61, 77, 125);
                    btnSelected.Top = flowLayoutPanel.Top + item.Top;
                }
                else
                {
                    item.BackColor = Color.Transparent;
                    item.ForeColor = Color.White;
                }
            }
        }
		private void SelectButtonProductRates()
		{
            try
            {
                SelectButton(btnProductRates);
                //btnProductRates.BackColor = Color.White;
                //btnProductRates.ForeColor = Color.FromArgb(61, 77, 125);
                //btnUnit.BackColor = btnMultiRates.BackColor = btnSlabs.BackColor = btnUserFields.BackColor = btnOpeningStock.BackColor = btnDeptStockLevel.BackColor = btnSuppliers.BackColor = Color.Transparent;
                //btnUnit.ForeColor = btnMultiRates.ForeColor = btnSlabs.ForeColor = btnUserFields.ForeColor = btnOpeningStock.ForeColor = btnDeptStockLevel.ForeColor = btnSuppliers.ForeColor = Color.White;
                //btnSelected.Top = flowLayoutPanel.Top + btnProductRates.Top;
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void SelectButtonUnits()
		{
            try
            {
                SelectButton(btnUnit);
                //btnUnit.BackColor = Color.White;
                //btnUnit.ForeColor = Color.FromArgb(61, 77, 125);
                //btnProductRates.BackColor = btnMultiRates.BackColor = btnSlabs.BackColor = btnUserFields.BackColor = btnOpeningStock.BackColor = btnDeptStockLevel.BackColor = btnSuppliers.BackColor = Color.Transparent;
                //btnProductRates.ForeColor = btnMultiRates.ForeColor = btnSlabs.ForeColor = btnUserFields.ForeColor = btnOpeningStock.ForeColor = btnDeptStockLevel.ForeColor = btnSuppliers.ForeColor = Color.White;
                //btnSelected.Top = flowLayoutPanel.Top + btnUnit.Top;
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void SelectButtonMultiRates()
		{
            try
            {
                SelectButton(btnMultiRates);
                //btnMultiRates.BackColor = Color.White;
                //btnMultiRates.ForeColor = Color.FromArgb(61, 77, 125);
                //btnProductRates.BackColor = btnUnit.BackColor = btnSlabs.BackColor = btnUserFields.BackColor = btnOpeningStock.BackColor = btnDeptStockLevel.BackColor = btnSuppliers.BackColor = Color.Transparent;
                //btnProductRates.ForeColor = btnUnit.ForeColor = btnSlabs.ForeColor = btnUserFields.ForeColor = btnOpeningStock.ForeColor = btnDeptStockLevel.ForeColor = btnSuppliers.ForeColor = Color.White;
                //btnSelected.Top = flowLayoutPanel.Top + btnMultiRates.Top;
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void SelectButtonSlabs()
		{
            try
            {
                SelectButton(btnSlabs);
                //btnSlabs.BackColor = Color.White;
                //btnSlabs.ForeColor = Color.FromArgb(61, 77, 125);
                //btnProductRates.BackColor = btnUnit.BackColor = btnMultiRates.BackColor = btnUserFields.BackColor = btnOpeningStock.BackColor = btnDeptStockLevel.BackColor = btnSuppliers.BackColor = Color.Transparent;
                //btnProductRates.ForeColor = btnUnit.ForeColor = btnMultiRates.ForeColor = btnUserFields.ForeColor = btnOpeningStock.ForeColor = btnDeptStockLevel.ForeColor = btnSuppliers.ForeColor = Color.White;
                //btnSelected.Top = flowLayoutPanel.Top + btnSlabs.Top;
            }
            catch (Exception)
            {
                throw;
            }
		}
        private void SelectButtonUserFields()
        {
            try
            {
                SelectButton(btnUserFields);
                //btnUserFields.BackColor = Color.White;
                //btnUserFields.ForeColor = Color.FromArgb(61, 77, 125);
                //btnProductRates.BackColor = btnUnit.BackColor = btnMultiRates.BackColor = btnSlabs.BackColor = btnOpeningStock.BackColor = btnDeptStockLevel.BackColor = btnSuppliers.BackColor = Color.Transparent;
                //btnProductRates.ForeColor = btnUnit.ForeColor = btnMultiRates.ForeColor = btnSlabs.ForeColor = btnOpeningStock.ForeColor = btnDeptStockLevel.ForeColor = btnSuppliers.ForeColor = Color.White;
                //btnSelected.Top = flowLayoutPanel.Top + btnUserFields.Top;
            }
            catch (Exception)
            {
                throw;
            }
        }
		private void SelectButtonOpeningStock()
		{
			try
			{
                SelectButton(btnOpeningStock);
                //btnOpeningStock.BackColor = Color.White;
                //btnOpeningStock.ForeColor = Color.FromArgb(61, 77, 125);
                //btnProductRates.BackColor = btnUnit.BackColor = btnMultiRates.BackColor = btnSlabs.BackColor = btnUserFields.BackColor = btnDeptStockLevel.BackColor = btnSuppliers.BackColor = Color.Transparent;
                //btnProductRates.ForeColor = btnUnit.ForeColor = btnMultiRates.ForeColor = btnSlabs.ForeColor = btnUserFields.ForeColor = btnDeptStockLevel.ForeColor = btnSuppliers.ForeColor = Color.White;
                //btnSelected.Top = flowLayoutPanel.Top + btnOpeningStock.Top;
			}
			catch(Exception)
			{
				throw;
			}
		}
        private void SelectButtonDepotStockLevel()
		{
			try
			{
                SelectButton(btnDeptStockLevel);
                //btnDeptStockLevel.BackColor = Color.White;
                //btnDeptStockLevel.ForeColor = Color.FromArgb(61, 77, 125);
                //btnProductRates.BackColor = btnUnit.BackColor = btnMultiRates.BackColor = btnSlabs.BackColor = btnUserFields.BackColor=btnOpeningStock.BackColor = btnSuppliers.BackColor = Color.Transparent;
                //btnProductRates.ForeColor = btnUnit.ForeColor = btnMultiRates.ForeColor = btnSlabs.ForeColor = btnUserFields.ForeColor = btnOpeningStock.ForeColor = btnSuppliers.ForeColor = Color.White;
                //btnSelected.Top = flowLayoutPanel.Top + btnDeptStockLevel.Top;
			}
			catch(Exception)
			{
				throw;
			}
		}
        private void SelectButtonSupplier()
        {
            try
            {
                SelectButton(btnSuppliers);
                //btnSuppliers.BackColor = Color.White;
                //btnSuppliers.ForeColor = Color.FromArgb(61, 77, 125);
                //btnProductRates.BackColor = btnUnit.BackColor = btnMultiRates.BackColor = btnSlabs.BackColor = btnUserFields.BackColor = btnOpeningStock.BackColor = btnDeptStockLevel.BackColor = Color.Transparent;
                //btnProductRates.ForeColor = btnUnit.ForeColor = btnMultiRates.ForeColor = btnSlabs.ForeColor = btnUserFields.ForeColor = btnOpeningStock.ForeColor = btnDeptStockLevel.ForeColor = Color.White;
                //btnSelected.Top = flowLayoutPanel.Top + btnSuppliers.Top;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonPassport()
        {
            try
            {
                SelectButton(btnPassportDetails);                
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonWork()
        {
            try
            {
                SelectButton(btnWork);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonSkills()
        {
            try
            {
                SelectButton(btnSkill);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonImage()
        {
            try
            {
                SelectButton(btnImage);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ShowProductSupplier()
        {
            string sql = @"select supp.id,supp.Code,supp.Name,case when mapp.id is null then 0 else 1 end as sel  from TB_ADM_Supplier supp 
            LEFT JOIN TB_ADM_ProductSupplierMapping mapp on mapp.FK_SupplierID = supp.id and mapp.FK_ProductID=" + (m_Product == null ? 0 : m_Product.id);
            sql += " order by supp.Name asc ";
            m_ProductSupplierMapps = sqlhelper.FillData(sql);
            BindSupplierGrid();
        }
        public int GetEAN13CheckDigit(string code12)
        {
            if (string.IsNullOrWhiteSpace(code12) || code12.Length != 12)
                throw new ArgumentException("EAN-13 requires exactly 12 digits.");

            int sum = 0;

            for (int i = 0; i < 12; i++)
            {
                int digit = code12[i] - '0';

                // Positions are counted from left starting at 1
                if ((i + 1) % 2 == 0)
                    sum += digit * 3;
                else
                    sum += digit;
            }

            return (10 - (sum % 10)) % 10;
        }
        private string GenerateInterBarcode(string sUnitID)
        {
            string sNextID = (NewRecord ? (db.Products.Max(x => x.id).ToInt32() + 1) : m_Product.id).ToString("0000");
            string code12 = "1" + DateTime.Now.ToString("yyMMdd") + sNextID.Substring(sNextID.Length - 4, 4) + sUnitID;
            return code12 + GetEAN13CheckDigit(code12).ToString();
        }
        private void BindGrid()
        {
            try
            {
                
                dgStockLevel.AutoGenerateColumns = false;
                bindStockLevel.DataSource = null;
                bindStockLevel.DataSource = m_DepotStockLevels;
                dgStockLevel.DataSource = bindStockLevel;

            }
            catch (Exception)
            {

                throw;
            }
        }
        private void BindUnitGrid()
        {
            try
            {

                dgUnits.AutoGenerateColumns = false;
                bindUnits.DataSource = null;
                bindUnits.DataSource = m_Units;
                dgUnits.DataSource = bindUnits;

            }
            catch (Exception)
            {

                throw;
            }
        }
        private void BindSupplierGrid()
        {
            dgProductSupplier.AutoGenerateColumns = false;
            dgProductSupplier.DataSource = m_ProductSupplierMapps.DefaultView;
        }

        private void BindProfileWorkDTLGrid()
        {
            try
            {
                dgvWorkExp.AutoGenerateColumns = false;
                bindWorkExp.DataSource = null;
                bindWorkExp.DataSource = m_ProfileWorkDTLs;
                dgvWorkExp.DataSource = bindWorkExp;

            }
            catch (Exception)
            {

                throw;
            }
        }
        private void BindMultiCodeGrid()
        {
            try
            {

                dgMultiCode.AutoGenerateColumns = false;
                bindMultiCode.DataSource = null;
                bindMultiCode.DataSource = m_MultiCodes;
                dgMultiCode.DataSource = bindMultiCode;

            }
            catch (Exception)
            {

                throw;
            }
        }
        private void BindProfileSkillDTLs()
        {
            try
            {                
                foreach (Control item in pnlSkills.Controls)
                {
                    int iSkillID = item.Tag.ToInt32();
                    ProfileSkillDTL dtl = m_ProfileSkillDTLs.FirstOrDefault(x => x.FK_MVSkillId == iSkillID);
                    (item as CheckBox).Checked = dtl != null && dtl.Value == true; 
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private void SetSkillDTLs()
        {
            try
            {
                foreach (Control item in pnlSkills.Controls)
                {
                    int iSkillID = item.Tag.ToInt32();
                    bool value = (item as CheckBox).Checked;
                    ProfileSkillDTL dtl = m_ProfileSkillDTLs.FirstOrDefault(x => x.FK_MVSkillId == iSkillID);
                    if(dtl != null)
                    {
                        dtl.Value = value;
                    }
                    else
                    {
                        m_ProfileSkillDTLs.Add(new ProfileSkillDTL
                        {
                            FK_MVSkillId = iSkillID,
                            Value = value
                        });
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private bool isBarcodeAlreadyExist(bool blnReload = false)
        {
            List<string> sCurrentBarcodes = new List<string>();
            if (txtCode.Text.Trim() != "" && txtCode.Text.Trim() != "0") { sCurrentBarcodes.Add(txtCode.Text); }
            if (txtInterBarcode.Text.Trim() != "" && txtInterBarcode.Text.Trim() != "0") { sCurrentBarcodes.Add(txtInterBarcode.Text); }
            if (txtBarcodeUnit1.Text.Trim() != "" && txtBarcodeUnit1.Text.Trim() != "0") { sCurrentBarcodes.Add(txtBarcodeUnit1.Text); }
            if (txtBarcodeUnit2.Text.Trim() != "" && txtBarcodeUnit2.Text.Trim() != "0") { sCurrentBarcodes.Add(txtBarcodeUnit2.Text); }
            if (txtBarcodeUnit3.Text.Trim() != "" && txtBarcodeUnit2.Text.Trim() != "0") { sCurrentBarcodes.Add(txtBarcodeUnit3.Text); }
            if (txtBarcodeUnit4.Text.Trim() != "" && txtBarcodeUnit2.Text.Trim() != "0") { sCurrentBarcodes.Add(txtBarcodeUnit4.Text); }
            bool blnAnyDuplicates=sCurrentBarcodes.GroupBy(x => x.ToUpper()).Any(g => g.Count() > 1);
            if (blnAnyDuplicates)
            {
                atMessageBox.Show(MessageKeys.MsgBarcodeCannotBeDuplicated);
                return true;
            }
            SqlHelper _sqlHelper;
            DataSet dsResult = new DataSet();
            foreach(string sBarcode in sCurrentBarcodes)
            {
                _sqlHelper = new SqlHelper();
                _sqlHelper.SPName = "spisDuplicateBarcode";
                SqlParameter _paramBarcode = new SqlParameter("Barcode", SqlDbType.VarChar);
                _paramBarcode.Value = sBarcode;
                SqlParameter _paramCurrentProductID = new SqlParameter("CurrentProductID", SqlDbType.VarChar);
                _paramCurrentProductID.Value =m_Product==null?0:m_Product.id;
                _sqlHelper.SqlParameters = new List<SqlParameter>();
                _sqlHelper.SqlParameters.Add(_paramBarcode);
                _sqlHelper.SqlParameters.Add(_paramCurrentProductID);
                dsResult= _sqlHelper.ExecuteProcedure();
                if (dsResult.Tables[0].Rows.Count > 0)
                {
                    if(blnReload)
                    {
                        string name = dsResult.Tables[0].Rows[0]["Name"].ToString();
                        Product p = db.Products.FirstOrDefault(x => x.Name == name);
                        if (p != null)
                        {
                            ReLoadData(p.id);
                            onPopulate();
                            AfterOnPopulate();
                            return true;
                        }
                    }
                    atMessageBox.Show(MessageKeys.MsgBarcode+" " +sBarcode+" "+MessageKeys.MsgHasAlreadyUsedIn+" " + dsResult.Tables[0].Rows[0]["trtype"].ToString() + " " +MessageKeys.MsgForAnotherProduct + " : " + dsResult.Tables[0].Rows[0]["Name"].ToString());
                    if (sBarcode == txtCode.Text)
                    {
                        txtCode.Focus();
                    }
                    else if (sBarcode == txtInterBarcode.Text)
                    {
                        txtInterBarcode.Focus();
                    }
                    else if (sBarcode == txtBarcodeUnit1.Text)
                    {
                        tabProducts.SelectedTab = tabUnits;
                        txtBarcodeUnit1.Focus();
                    }
                    else if (sBarcode == txtBarcodeUnit2.Text)
                    {
                        tabProducts.SelectedTab = tabUnits;
                        txtBarcodeUnit2.Focus();
                    }
                    else if (sBarcode == txtBarcodeUnit3.Text)
                    {
                        tabProducts.SelectedTab = tabUnits;
                        txtBarcodeUnit3.Focus();
                    }
                    else if (sBarcode == txtBarcodeUnit4.Text)
                    {
                        tabProducts.SelectedTab = tabUnits;
                        txtBarcodeUnit4.Focus();
                    }
                    return true;
                }
            }
            return false;
        }
        private void HideTreeView(bool blnHide)
        {
            if (blnHide)
            {
                btnHideTree.Text = ">> Tree View";
                this.Width = panel1.Width = 825;
            }
            else
            {
                btnHideTree.Text = "<< Tree View";
                this.Width = panel1.Width = 1020;
            }
            this.Refresh();
        }
        #endregion

        #region Public Methods
        public override void ReLoadData(int _ID)
		{
            try
            {
                ClearAll();
               
                db = atContext.CreateContext();
                m_Product = db.Products.Where(x => x.id == _ID).Single();
                if (m_Product != null)
                {
                    #region FillValueFromProductTable
                    txtCode.Text = m_Product.Code;
                    txtProductName.Text = m_Product.Name;
                    txtDescription.Text = m_Product.Description;
                    rbtActive.Checked = rbtProfileActive.Checked = m_Product.Status == 1 ? true : false;
                    rbtInactive.Checked = rbtProfileInactive.Checked = m_Product.Status == 1 ? false : true;
                    cmbProductGroup.SelectedValue = cmbProfileGroup.SelectedValue = m_Product.FK_ProductGroupID.ToString2().ToInt32();
                    cmbProductSubGroup.SelectedValue = m_Product.FK_ProductSubGroupID ?? 0;
                    cmbProductCategory.SelectedValue = m_Product.FK_ProductCategoryID ?? 0;
                    cmbProductBrand.SelectedValue = m_Product.FK_ProductBrandID ?? 0;
                    m_OldGroupNode = GetGroupTreeNode(m_Product.FK_ProductGroupID.ToInt32());
                    txtInterBarcode.Text = m_Product.InterNationalBarcode;
                    chkserialized.Checked = m_Product.Serialized.toBool();
                    chkMenuItem.Checked = m_Product.MenuItem.toBool();
                    chkfavouriteitem.Checked = m_Product.POSFavourite.toBool();
                    if (GlobalFunctions.blnIntegratePRSCartMobileApp && m_Product.FK_Family != null)
                    {
                        cmbfamily.SelectedValue = m_Product.FK_Family;
                    }
                    #endregion

                    #region FillValueFromProductUnitTable

                    //Base Unit
                    m_ProductBaseUnit = db.ProductUnits.Where(x => x.FK_ProductID == m_Product.id && x.isBaseUnit == 1).SingleOrDefault();
                    if (m_ProductBaseUnit != null)
                    {
                        txtBaseUnit.Text = m_ProductBaseUnit.Name;

                        m_BaseUnitProductRate = db.ProductRates.Where(x => x.FK_ProductID == m_Product.id && x.FK_UnitID == m_ProductBaseUnit.id
                            && x.isDefault == true && x.FK_BatchID == null && x.FK_RateID == null).SingleOrDefault();
                    }

                    //Addln Units
                    List<ProductUnit> productunits = db.ProductUnits.Where(x => x.FK_ProductID == m_Product.id && (x.isBaseUnit != 1 || x.isBaseUnit == null)).OrderBy(x => x.id).ToList();
                    m_Units = new List<ProductUnit>(productunits);
                    if (m_Units == null) m_Units = new List<ProductUnit>();
                    int AdditionalUnitNumber = 0;
                    foreach (ProductUnit pu in productunits)
                    {
                        AdditionalUnitNumber++;
                        if (AdditionalUnitNumber == 1)	//AddlUnit1
                        {
                            m_AdditionalUnit1 = pu;
                            txtUnit1.Text = pu.Name;
                            txtCF1.Value = pu.CF.Value;
                            txtRevCF1.Value = pu.RevCF.Value;

                            m_Units.Remove(m_Units.FirstOrDefault(x => x.id == pu.id));
                        }
                        else if (AdditionalUnitNumber == 2)	//AddlUnit2
                        {
                            m_AdditionalUnit2 = pu;
                            txtUnit2.Text = pu.Name;
                            txtCF2.Value = pu.CF.Value;
                            txtRevCF2.Value = pu.RevCF.Value;

                            m_Units.Remove(m_Units.FirstOrDefault(x => x.id == pu.id));
                        }
                        else if (AdditionalUnitNumber == 3)	//AddlUnit3
                        {
                            m_AdditionalUnit3 = pu;
                            txtUnit3.Text = pu.Name;
                            txtCF3.Value = pu.CF.Value;
                            txtRevCF3.Value = pu.RevCF.Value;

                            m_Units.Remove(m_Units.FirstOrDefault(x => x.id == pu.id));
                        }
                        else if (AdditionalUnitNumber == 4)	//AddlUnit4
                        {
                            m_AdditionalUnit4 = pu;
                            txtUnit4.Text = pu.Name;
                            txtCF4.Value = pu.CF.Value;
                            txtRevCF4.Value = pu.RevCF.Value;

                            m_Units.Remove(m_Units.FirstOrDefault(x => x.id == pu.id));
                        }
                    }


                    FillDefaultUnitAndOpenStkUnitCombos();
                    UpdateUnitCaptions();
                    //FillDefaultSalesUnit();
                    #endregion

                    #region FillValueFromProductRateTable
                    m_ProductRates = db.ProductRates.Where(x => x.FK_ProductID == m_Product.id && x.isDefault == true).ToList();

                    //Default Rate 
                    m_DefaultProductRate = m_ProductRates.Where(x => (x.FK_UnitID == null && x.FK_BatchID == null && x.FK_RateID == null)).SingleOrDefault();
                    if (m_DefaultProductRate != null)
                    {
                        txtPurchaseRate.Value = m_DefaultProductRate.PurchaseRate.Value;
                        if (m_DefaultProductRate.WACCost != null)
                        {
                            txtWAC.Value = m_DefaultProductRate.WACCost.Value;
                        }
                        txtSalesRate.Value = m_DefaultProductRate.SalesRate.Value;
                        txtMRP.Value = m_DefaultProductRate.MRPRate.Value;
                        txtMinSalesRate.Value = m_DefaultProductRate.MinimumSalesRate.Value;
                        //txtProfitAmount.Value = txtSalesRate.Value - txtPurchaseRate.Value;
                        //CalcProfitPercFromAmount();
                    }

                    //Unitwise Rate1
                    if (m_AdditionalUnit1 != null)
                    {
                        m_UnitProductRate1 = m_ProductRates.Where(x => (x.FK_UnitID == m_AdditionalUnit1.id && x.FK_BatchID == null && x.FK_RateID == null)).SingleOrDefault();
                        if (m_UnitProductRate1 != null && m_UnitProductRate1.FK_UnitID != null)
                        {
                            txtPurRate1.Value = m_UnitProductRate1.PurchaseRate.ToDecimal();
                            txtSalesRate1.Value = m_UnitProductRate1.SalesRate.ToDecimal();
                            txtBarcodeUnit1.Text = m_UnitProductRate1.UnitBarcode;
                        }
                    }

                    //Unitwise Rate2
                    if (m_AdditionalUnit2 != null)
                    {
                        m_UnitProductRate2 = m_ProductRates.Where(x => (x.FK_UnitID == m_AdditionalUnit2.id && x.FK_BatchID == null && x.FK_RateID == null)).SingleOrDefault();
                        if (m_UnitProductRate2 != null && m_UnitProductRate2.FK_UnitID != null)
                        {
                            txtPurRate2.Value = m_UnitProductRate2.PurchaseRate.ToDecimal();
                            txtSalesRate2.Value = m_UnitProductRate2.SalesRate.ToDecimal();
                            txtBarcodeUnit2.Text = m_UnitProductRate2.UnitBarcode;
                        }
                    }

                    //Unitwise Rate3
                    if (m_AdditionalUnit3 != null)
                    {
                        m_UnitProductRate3 = m_ProductRates.Where(x => (x.FK_UnitID == m_AdditionalUnit3.id && x.FK_BatchID == null && x.FK_RateID == null)).SingleOrDefault();
                        if (m_UnitProductRate3 != null && m_UnitProductRate3.FK_UnitID != null)
                        {
                            txtPurRate3.Value = m_UnitProductRate3.PurchaseRate.ToDecimal();
                            txtSalesRate3.Value = m_UnitProductRate3.SalesRate.ToDecimal();
                            txtBarcodeUnit3.Text = m_UnitProductRate3.UnitBarcode;
                        }
                    }

                    //Unitwise Rate4
                    if (m_AdditionalUnit4 != null)
                    {
                        m_UnitProductRate4 = m_ProductRates.Where(x => (x.FK_UnitID == m_AdditionalUnit4.id && x.FK_BatchID == null && x.FK_RateID == null)).SingleOrDefault();
                        if (m_UnitProductRate4 != null)
                        {
                            txtPurRate4.Value = m_UnitProductRate4.PurchaseRate.ToDecimal();
                            txtSalesRate4.Value = m_UnitProductRate4.SalesRate.ToDecimal();
                            txtBarcodeUnit4.Text = m_UnitProductRate4.UnitBarcode;
                        }
                    }

                    //Multirate1
                    m_MultiRate1 = m_ProductRates.Where(x => (x.FK_RateID == 1 && x.FK_BatchID == null && x.FK_UnitID == null)).SingleOrDefault();
                    if (m_MultiRate1 != null)
                    {
                        txtPurMulRate1.Value = m_MultiRate1.PurchaseRate.ToDecimal();
                        txtSalesMulRate1.Value = m_MultiRate1.SalesRate.ToDecimal();
                    }

                    //Multirate2
                    m_MultiRate2 = m_ProductRates.Where(x => (x.FK_RateID == 2 && x.FK_BatchID == null && x.FK_UnitID == null)).SingleOrDefault();
                    if (m_MultiRate2 != null)
                    {
                        txtPurMulRate2.Value = m_MultiRate2.PurchaseRate.ToDecimal();
                        txtSalesMulRate2.Value = m_MultiRate2.SalesRate.ToDecimal();
                    }

                    //Multirate3
                    m_MultiRate3 = m_ProductRates.Where(x => (x.FK_RateID == 3 && x.FK_BatchID == null && x.FK_UnitID == null)).SingleOrDefault();
                    if (m_MultiRate3 != null)
                    {
                        txtPurMulRate3.Value = m_MultiRate3.PurchaseRate.ToDecimal();
                        txtSalesMulRate3.Value = m_MultiRate3.SalesRate.ToDecimal();
                    }

                    //Multirate4
                    m_MultiRate4 = m_ProductRates.Where(x => (x.FK_RateID == 4 && x.FK_BatchID == null && x.FK_UnitID == null)).SingleOrDefault();
                    if (m_MultiRate4 != null)
                    {
                        txtPurMulRate4.Value = m_MultiRate4.PurchaseRate.ToDecimal();
                        txtSalesMulRate4.Value = m_MultiRate4.SalesRate.ToDecimal();
                    }

                    //Multirate5
                    m_MultiRate5 = m_ProductRates.Where(x => (x.FK_RateID == 5 && x.FK_BatchID == null && x.FK_UnitID == null)).SingleOrDefault();
                    if (m_MultiRate5 != null)
                    {
                        txtPurMulRate5.Value = m_MultiRate5.PurchaseRate.ToDecimal();
                        txtSalesMulRate5.Value = m_MultiRate5.SalesRate.ToDecimal();
                    }

                    if (m_ProductBaseUnit != null)
                    {
                        m_BaseUnitMultiRate1 = m_ProductRates.Where(x => (x.FK_RateID == 1 && x.FK_BatchID == null && x.FK_UnitID == m_ProductBaseUnit.id)).SingleOrDefault();
                        m_BaseUnitMultiRate2 = m_ProductRates.Where(x => (x.FK_RateID == 2 && x.FK_BatchID == null && x.FK_UnitID == m_ProductBaseUnit.id)).SingleOrDefault();
                        m_BaseUnitMultiRate3 = m_ProductRates.Where(x => (x.FK_RateID == 3 && x.FK_BatchID == null && x.FK_UnitID == m_ProductBaseUnit.id)).SingleOrDefault();
                        m_BaseUnitMultiRate4 = m_ProductRates.Where(x => (x.FK_RateID == 4 && x.FK_BatchID == null && x.FK_UnitID == m_ProductBaseUnit.id)).SingleOrDefault();
                        m_BaseUnitMultiRate5 = m_ProductRates.Where(x => (x.FK_RateID == 5 && x.FK_BatchID == null && x.FK_UnitID == m_ProductBaseUnit.id)).SingleOrDefault();

                    }
                    #endregion

                    #region FillValueFromProductVRLTable
                    m_ProductVRL = db.ProductVRLs.Where(x => x.FK_ProductID == m_Product.id).SingleOrDefault();
                    if (m_ProductVRL != null)
                    {
                        txtMinimum.Value = m_ProductVRL.MinLimit.Value;
                        txtReOrder.Value = m_ProductVRL.ReorderLimit.Value;
                        txtMaximum.Value = m_ProductVRL.MaxLimit.Value;
                        chkNonStockItem.Checked = m_ProductVRL.IsNonStock == 1 ? true : false;
                        chkRawMaterialItem.Checked = m_ProductVRL.IsRawMaterial ?? false;
                        chkWeighingScale.Checked = m_ProductVRL.IsWeighingScaleProduct == 1 ? true : false;
                        cmbPurchaseUnit.SelectedValue = m_ProductVRL.FK_DefaultPurchaseUnit.ToString2().ToInt32();
                        cmbSalesUnit.SelectedValue = m_ProductVRL.FK_DefaultSalesUnit.ToString2().ToInt32();
                        cmbReportUnit1.SelectedValue = m_ProductVRL.FK_ReportUnit1.ToString2().ToInt32();
                        cmbReportUnit2.SelectedValue = m_ProductVRL.FK_ReportUnit2.ToString2().ToInt32();
                        cmbOtherUnit1.SelectedValue = m_ProductVRL.FK_OtherUnit1.ToString2().ToInt32();
                        cmbOtherUnit2.SelectedValue = m_ProductVRL.FK_OtherUnit2.ToString2().ToInt32();
                        cmbWeighMethod.SelectedValue = m_ProductVRL.WeighScaleReadMode.ToString2().ToInt32();
                        txtHSNCode.Text = m_ProductVRL.HSNCode;
                        cmbUserField1.Text = m_ProductVRL.UserField1;
                        cmbUserField2.Text = m_ProductVRL.UserField2;
                        cmbUserField3.Text = m_ProductVRL.UserField3;
                        cmbUserField4.Text = m_ProductVRL.UserField4;
                        cmbUserField5.Text = m_ProductVRL.UserField5;
                        cmbUserField6.Text = m_ProductVRL.UserField6;
                        cmbUserField7.Text = m_ProductVRL.UserField7;
                        cmbUserField8.Text = m_ProductVRL.UserField8;
                        cmbUserField9.Text = m_ProductVRL.UserField9;
                        cmbUserField10.Text = m_ProductVRL.UserField10;
                        chksensescale.Checked = m_ProductVRL.SenseWeighScale.toBool();
                        atimageframe.ImageData = m_ProductVRL.ProductImage;
                        txtWeight.Value = m_ProductVRL.Weight ?? 0;
                        txtPLUNo.Value = m_ProductVRL.PLUNO.toInt32();

                        atImageFrame1.ImageData = m_ProductVRL.ProductImage1;
                        cmbCountry.Text = m_ProductVRL.Country;
                        if (m_ProductVRL.CountryCode != null)
                            cmbCountry.SelectedValue = m_ProductVRL.CountryCode;
                        txtPassNo.Text = m_ProductVRL.PassportNo;
                        if (m_ProductVRL.PassportIssueDate.HasValue)
                            dtpPassIssueDate.Value = m_ProductVRL.PassportIssueDate.Value;
                        if (m_ProductVRL.PassportExpiryDate.HasValue)
                            dtpPassExpiryDate.Value = m_ProductVRL.PassportExpiryDate.Value;
                        txtPassPlaceofIssue.Text = m_ProductVRL.PassportIssuePlace;

                        txtVisaNo.Text = m_ProductVRL.VisaNo;
                        if (m_ProductVRL.VisaIssueDate.HasValue)
                            dtpVisaIssueDate.Value = m_ProductVRL.VisaIssueDate.Value;
                        if (m_ProductVRL.VisaExpiryDate.HasValue)
                            dtpVisaExpiryDate.Value = m_ProductVRL.VisaExpiryDate.Value;

                        attachPassport.ImageData = m_ProductVRL.PassportImage;
                        attachVisa.ImageData = m_ProductVRL.VisaImage;
                        if (m_ProductVRL.BirthDate.HasValue)
                            dtpBirthDate.Value = m_ProductVRL.BirthDate.Value;
                        txtBirthPlace.Text = m_ProductVRL.BirthPlace;
                        txtLastName.Text = m_ProductVRL.LastName;
                        txtFirstName.Text = m_ProductVRL.FirstName;
                        txtMiddleName.Text = m_ProductVRL.MiddleName;
                        txtAge.Text = m_ProductVRL.Age;
                        cmbReligion.Text = m_ProductVRL.Religion;
                        txtBodyHeight.Text = m_ProductVRL.BodyHeight;
                        txtBodyWeight.Text = m_ProductVRL.BodyWeight;
                        cmbMaritalStatus.Text = m_ProductVRL.MaritalStatus;
                        txtNoofChildrens.Value = m_ProductVRL.NoofChildren ?? 0;
                        txtBenName.Text = m_ProductVRL.BeneficiaryName;
                        txtBenContactNo.Text = m_ProductVRL.BeneficiaryContactNo;
                        txtBenRelation.Text = m_ProductVRL.BeneficiaryRelation;
                        txtMothersName.Text = m_ProductVRL.MotherName;
                        rbtHighSchoolYes.Checked = m_ProductVRL.IsHighSchoolGraduate ?? false;
                        rbtHighSchoolNo.Checked = !m_ProductVRL.IsHighSchoolGraduate ?? false;
                        rbtCollegeYes.Checked = m_ProductVRL.IsCollegeGraduate ?? false;
                        rbtCollegeNo.Checked = !m_ProductVRL.IsCollegeGraduate ?? false;
                        rbtVocationYes.Checked = m_ProductVRL.IsVocationalCourse ?? false;
                        rbtVocationNo.Checked = !m_ProductVRL.IsVocationalCourse ?? false;
                        txtLanMotherTongue.Text = m_ProductVRL.LangMotherTongue;
                        SetLangSkill(pnlEngSkill, m_ProductVRL.LangEnglish);
                        SetLangSkill(pnlAraSkill, m_ProductVRL.LangArabic);
                        txtLangOther.Text = m_ProductVRL.LangOther;

                    }
                    #endregion

                    #region FillValurFromProductSlabs
                    //**Slab Discount Section**//
                    List<ProductSlab> productSlabs = db.ProductSlabs.Where(x => x.FK_ProductID == m_Product.id).ToList();
                    if (productSlabs.Count > 0)
                    {
                        m_SlabPurchaseDiscount = productSlabs.Where(x => x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Purchase && x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.Discount).SingleOrDefault();
                        if (m_SlabPurchaseDiscount != null)
                        {
                            cmbPurDiscount.SelectedValue = m_SlabPurchaseDiscount.FK_SlabID.ToString2().ToInt32();
                        }
                        m_SlabSalesDiscount = productSlabs.Where(x => x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales && x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.Discount).SingleOrDefault();
                        if (m_SlabSalesDiscount != null)
                        {
                            cmbSalesDiscount.SelectedValue = m_SlabSalesDiscount.FK_SlabID.ToString2().ToInt32();
                        }
                        //**Slab ExciseDuty Section**//
                        m_SlabPurchaseExciseDuty = productSlabs.Where(x => x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Purchase && x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.ExciseDuty).SingleOrDefault();
                        if (m_SlabPurchaseExciseDuty != null)
                        {
                            cmbPurExciseDuty.SelectedValue = m_SlabPurchaseExciseDuty.FK_SlabID.ToString2().ToInt32();
                        }
                        m_SlabSalesExciseDuty = productSlabs.Where(x => x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales && x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.ExciseDuty).SingleOrDefault();
                        if (m_SlabSalesExciseDuty != null)
                        {
                            cmbSalesExiceDuty.SelectedValue = m_SlabSalesExciseDuty.FK_SlabID.ToString2().ToInt32();
                        }
                        //**Slab Tax1 Section**//   
                        m_SlabPurchaseTax1 = productSlabs.Where(x => x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Purchase && x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.TAX1).SingleOrDefault();
                        if (m_SlabPurchaseTax1 != null)
                        {
                            cmbPurTax1.SelectedValue = m_SlabPurchaseTax1.FK_SlabID.ToString2().ToInt32();
                        }
                        m_SlabSalesTax1 = productSlabs.Where(x => x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales && x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.TAX1).SingleOrDefault();
                        if (m_SlabSalesTax1 != null)
                        {
                            cmbSalesTax1.SelectedValue = m_SlabSalesTax1.FK_SlabID.ToString2().ToInt32();
                        }
                        //**Slab Tax2 Section**//   
                        m_SlabPurchaseTax2 = productSlabs.Where(x => x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Purchase && x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.TAX2).SingleOrDefault();
                        if (m_SlabPurchaseTax2 != null)
                        {
                            cmbPurTax2.SelectedValue = m_SlabPurchaseTax2.FK_SlabID.ToString2().ToInt32();
                        }
                        m_SlabSalesTax2 = productSlabs.Where(x => x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales && x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.TAX2).SingleOrDefault();
                        if (m_SlabSalesTax2 != null)
                        {
                            cmbSalesTax2.SelectedValue = m_SlabSalesTax2.FK_SlabID.ToString2().ToInt32();
                        }
                        //**Slab Tax3 Section**//   
                        m_SlabPurchaseTax3 = productSlabs.Where(x => x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Purchase && x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.TAX3).SingleOrDefault();
                        if (m_SlabPurchaseTax3 != null)
                        {
                            cmbPurTax3.SelectedValue = m_SlabPurchaseTax3.FK_SlabID.ToString2().ToInt32();
                        }
                        m_SlabSalesTax3 = productSlabs.Where(x => x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales && x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.TAX3).SingleOrDefault();
                        if (m_SlabSalesTax3 != null)
                        {
                            cmbSalesTax3.SelectedValue = m_SlabSalesTax3.FK_SlabID.ToString2().ToInt32();
                        }
                        //**Slab AddlTax Section**//   
                        m_SlabPurchaseAddlTax = productSlabs.Where(x => x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Purchase && x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.AdditionalTax).SingleOrDefault();
                        if (m_SlabPurchaseAddlTax != null)
                        {
                            cmbPurAddlTax.SelectedValue = m_SlabPurchaseAddlTax.FK_SlabID.ToString2().ToInt32();
                        }
                        m_SlabSalesAddlTax = productSlabs.Where(x => x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales && x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.AdditionalTax).SingleOrDefault();
                        if (m_SlabSalesAddlTax != null)
                        {
                            cmbSalesAddlTax.SelectedValue = m_SlabSalesAddlTax.FK_SlabID.ToString2().ToInt32();
                        }
                        //**Slab VAT Section**//
                        m_SlabPurchaseVAT = productSlabs.Where(x => x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Purchase && x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.VAT).SingleOrDefault();
                        if (m_SlabPurchaseVAT != null)
                        {
                            cmbPurVAT.SelectedValue = m_SlabPurchaseVAT.FK_SlabID.ToString2().ToInt32();
                        }
                        m_SlabSalesVAT = productSlabs.Where(x => x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales && x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.VAT).SingleOrDefault();
                        if (m_SlabSalesVAT != null)
                        {
                            cmbSalesVAT.SelectedValue = m_SlabSalesVAT.FK_SlabID.ToString2().ToInt32();
                        }
                        //**Slab GST Section**//
                        m_SlabPurchaseGST = productSlabs.Where(x => x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Purchase && x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.GST).SingleOrDefault();
                        if (m_SlabPurchaseGST != null)
                        {
                            cmbPurGST.SelectedValue = m_SlabPurchaseGST.FK_SlabID.ToString2().ToInt32();
                        }
                        m_SlabSalesGST = productSlabs.Where(x => x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales && x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.GST).SingleOrDefault();
                        if (m_SlabSalesGST != null)
                        {
                            cmbSalesGST.SelectedValue = m_SlabSalesGST.FK_SlabID.ToString2().ToInt32();
                        }
                    }
                    #endregion

                    #region Opening Stock
                    if (tabProducts.TabPages.Contains(tabOpeningStock))
                    {
                        m_ProductOpeningStock = db.ProductOpeningStocks.Where(x => x.FK_ProductID == m_Product.id).SingleOrDefault();
                        if (m_ProductOpeningStock != null)
                        {
                            dtpOpenStockDate.Value = m_ProductOpeningStock.VoucherDate.ToDateTime();
                            if (m_ProductOpeningStock.FK_DepoBranchID != null)
                            {
                                cmbOpenStockDepo.SelectedValue = m_ProductOpeningStock.FK_DepoBranchID;
                            }
                            if (m_ProductOpeningStock.FK_UnitID != null)
                            {
                                cmbOpenStockUnit.SelectedValue = m_ProductOpeningStock.FK_UnitID;
                            }
                            if (m_ProductOpeningStock.FK_RateID != null)
                            {
                                cmbOpenStockMultirate.SelectedValue = m_ProductOpeningStock.FK_RateID;
                            }
                            txtOpenStockQty.Value = m_ProductOpeningStock.Qty.ToDecimal();
                            txtOpenStockRate.Value = m_ProductOpeningStock.Rate.ToDecimal();
                            txtOpenStockUserType1.Text = m_ProductOpeningStock.UserType1;
                            txtOpenStockUserType2.Text = m_ProductOpeningStock.UserType2;
                            txtOpenStockUserType3.Text = m_ProductOpeningStock.UserType3;
                            txtOpenStockUserType4.Text = m_ProductOpeningStock.UserType4;
                        }
                    }
                    #endregion

                    #region Depot Stock Level
                    //Reload data to gridview function. First loading data to a list. 
                    m_DepotStockLevels = db.DepotStockLevels.Where(x => x.FK_ProductID == (int)m_Product.id).ToList();
                    if (m_DepotStockLevels == null)
                    {
                        m_DepotStockLevels = new List<DepotStockLevel>();
                    }
                    //After that reloading the data to another list for update work
                    m_OldDepotStockLevels = new List<DepotStockLevel>(m_DepotStockLevels);
                    //last binding the datagirdview with list.
                    BindGrid();
                    #endregion

                    #region More Units
                    int iUnitNo = 5;
                    foreach (var item in m_Units)
                    {
                        item.SlNo = iUnitNo++;
                        ProductRates m_MoreUnitProductRate = m_ProductRates.Where(x => (x.FK_UnitID == item.id && x.FK_BatchID == null && x.FK_RateID == null)).SingleOrDefault();
                        if (m_MoreUnitProductRate != null && m_MoreUnitProductRate.FK_UnitID != null)
                        {
                            item.PurchaseRate = m_MoreUnitProductRate.PurchaseRate.ToDecimal();
                            item.SalesRate = m_MoreUnitProductRate.SalesRate.ToDecimal();
                            item.UnitBarcode = m_MoreUnitProductRate.UnitBarcode;
                        }
                    }
                    m_OldUnits = new List<ProductUnit>(m_Units);
                    BindUnitGrid();
                    #endregion

                    #region Supplier
                    ShowProductSupplier();
                    BindSupplierGrid();
                    #endregion

                    #region Profile Work DTL
                    //Reload data to gridview function. First loading data to a list. 
                    m_ProfileWorkDTLs = db.ProfileWorkDTLs.Where(x => x.FK_ProductID == (int)m_Product.id).ToList();
                    if (m_ProfileWorkDTLs == null)
                    {
                        m_ProfileWorkDTLs = new List<ProfileWorkDTL>();
                    }
                    //After that reloading the data to another list for update work
                    m_OldProfileWorkDTLs = new List<ProfileWorkDTL>(m_ProfileWorkDTLs);
                    //last binding the datagirdview with list.
                    BindProfileWorkDTLGrid();
                    #endregion

                    #region Profile Skill DTL
                    //Reload data to gridview function. First loading data to a list. 
                    m_ProfileSkillDTLs = db.ProfileSkillDTLs.Where(x => x.FK_ProductID == (int)m_Product.id).ToList();
                    if (m_ProfileSkillDTLs == null)
                    {
                        m_ProfileSkillDTLs = new List<ProfileSkillDTL>();
                    }
                    //After that reloading the data to another list for update work
                    m_OldProfileSkillDTLs = new List<ProfileSkillDTL>(m_ProfileSkillDTLs);
                    //last binding the datagirdview with list.
                    BindProfileSkillDTLs();
                    #endregion

                    #region Multi-Code
                    m_MultiCodes = db.ProductMultiCodes.Where(x => x.FK_ProductID == (int)m_Product.id).ToList();
                    if (m_MultiCodes == null)
                    {
                        m_MultiCodes = new List<ProductMultiCode>();
                    }
                    m_OldMultiCodes = new List<ProductMultiCode>(m_MultiCodes);
                    BindMultiCodeGrid();
                    #endregion

                    ApplyVATInclChanges();

                    EditButton.Visible = true;
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Sequence contains more than one element"))
                {
                    EditButton.Visible = false;
                }
                else
                {
                    EditButton.Visible = true;
                }
                throw;
            } 
		}

        private void ApplyVATInclChanges()
        {
            int purVatSlabID = cmbPurVAT.SelectedValue.ToInt32();
            Slab purVatSlab = entVATSlabs.FirstOrDefault(x => x.id == purVatSlabID);
            txtVATPurchaseRate.Value = (purVatSlab.isInclusive == 1)
                    ? CalcExclRate(purVatSlab, txtPurchaseRate.Value)
                    : CalcInclRate(purVatSlab, txtPurchaseRate.Value);
            SwitchRateTextBoxes(txtPurchaseRate, txtVATPurchaseRate, purVatSlab.isInclusive == 1);


            int slsVatSlabID = cmbSalesVAT.SelectedValue.ToInt32();
            Slab slsVatSlab = entVATSlabs.FirstOrDefault(x => x.id == slsVatSlabID);
            txtVATSalesRate.Value = (slsVatSlab.isInclusive == 1)
                    ? CalcExclRate(slsVatSlab, txtSalesRate.Value)
                    : CalcInclRate(slsVatSlab, txtSalesRate.Value);
            SwitchRateTextBoxes(txtSalesRate, txtVATSalesRate, slsVatSlab.isInclusive == 1);
        }
        #endregion

        #region Populate Events
        private void GetSeqNo()
        {
            try
            {
                txtCode.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Product, 0, 0, txtCode.Text);
                
                txtPLUNo.Value = db.ProductVRLs.Where(x => x.IsWeighingScaleProduct == 1).Max(x => x.PLUNO == null ? 0 : x.PLUNO).ToString().ToDecimal() + 1;
            }
            catch (Exception)
            {
                atMessageBox.Show(MessageKeys.MsgCannotFetchNextSeriesNumberFromParamlistPleaseEnterTheNextSeriesManually);
                return;
            }
        }
        private void SuggestUnitName()
        {
            if (GlobalFunctions.blnUnit)
            {
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                SqlHelper sqlHelper = new SqlHelper();
                DataSet dsUnits = sqlHelper.ExecuteProcedure("SP_GetProductUnitNames", sqlParameters);
                if (dsUnits.Tables.Count == 0) return;
                DataTable dt = dsUnits.Tables[0];
                List<ProductUnit> entUnits = new List<ProductUnit>();
                foreach (DataRow item in dt.Rows)
                {
                    entUnits.Add(new ProductUnit() { Name = item["Name"].ToString2() , LocationID = GlobalFunctions.LoginLocationID});
                }
                if (entUnits.Count() >= 1)
                {
                    txtBaseUnit.LoadSuggest(entUnits, "Name");
                    txtUnit1.LoadSuggest(entUnits, "Name");
                    txtUnit2.LoadSuggest(entUnits, "Name");
                    txtUnit3.LoadSuggest(entUnits, "Name");
                    txtUnit4.LoadSuggest(entUnits, "Name");
                }
            }
        }
        private void PopulateFamily()
        {
            var _products = db.Products.Select(x=> new
            {
              id=x.id,
              Name=x.Name
            }).OrderBy(x => x.Name).ToList();
            cmbfamily.DataSource = _products;
            cmbfamily.DisplayMember = "Name";
            cmbfamily.ValueMember = "id";
        }
        private void PopulateWeighScaleMethods()
        {
            entWeighMethods = db.MasterValues.Where(x => x.FK_MasterTypeID ==(int)ENMasterTypeT4.WeighScaleReadMethod).OrderBy(x => x.Name).ToList();
            cmbWeighMethod.DisplayMember = "Description";
            cmbWeighMethod.ValueMember = "id";
            cmbWeighMethod.DataSource = entWeighMethods;
            chksensescale.Visible = lblWeighjingScaleMethod.Visible = cmbWeighMethod.Visible = lblPLUNo.Visible = txtPLUNo.Visible = false;
        }
        private void PopulateProductGroup()
        {
            loadingGroup = true;
            try
            {
                
                if (GlobalFunctions.blnLoginUserWiseProductGroup && !GlobalFunctions.blnIsAdmin
                        && db.LoginUserProductGroupMapps.Any(x => x.FK_UserID == GlobalFunctions.LoginUserID))
                {
                   var res=  (from gr in db.ProductGroups
                     join mapp in db.LoginUserProductGroupMapps
                     on gr.id equals mapp.FK_ProductGroupID
                     where
                      ((GlobalFunctions.blnFilterBranchInMasters == false 
                      || GlobalFunctions.entCurrentLocations.Contains((int)gr.LocationID))
                       || gr.id == 1
                       )
                     && mapp.FK_UserID == GlobalFunctions.LoginUserID
                     orderby gr.Name
                     select gr
                               ).ToList();

                    cmbProductGroup.DataSource = cmbProfileGroup.DataSource = res;
                    

                }
                else
                {
                    cmbProductGroup.DataSource = cmbProfileGroup.DataSource = db.ProductGroups
                        .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))
                                        ||
                                        x.id == 1)
                        .OrderBy(x => x.Name);
                }
                cmbProductGroup.DisplayMember = cmbProfileGroup.DisplayMember  = "Name";
                cmbProductGroup.ValueMember = cmbProfileGroup.ValueMember = "id";
                cmbProductGroup.SelectedIndex = cmbProfileGroup.SelectedIndex = - 1;
                if (iLastProductGroup > 0)
                    cmbProductGroup.SelectedValue = iLastProductGroup;
            }
            catch (Exception)
            {
                throw;
            }
            loadingGroup = false;
        }
        private void PopulateMultiRateName()
        {
            try
            {
                if (GlobalFunctions.LanguageCulture == "en-US")
                {
                    List<MultiRate> multiRates = db.MultiRates.ToList();
                    lblPurMultiRate1.Text = multiRates.Where(x => x.id == 1).Select(x => x.RateName).First().ToString2() + " :";
                    lblPurMultiRate2.Text = multiRates.Where(x => x.id == 2).Select(x => x.RateName).First().ToString2() + " :";
                    lblPurMultiRate3.Text = multiRates.Where(x => x.id == 3).Select(x => x.RateName).First().ToString2() + " :";
                    lblPurMultiRate4.Text = multiRates.Where(x => x.id == 4).Select(x => x.RateName).First().ToString2() + " :";
                    lblPurMultiRate5.Text = multiRates.Where(x => x.id == 5).Select(x => x.RateName).First().ToString2() + " :";
                    lblSalesMultiRate1.Text = lblPurMultiRate1.Text;
                    lblSalesMultiRate2.Text = lblPurMultiRate2.Text;
                    lblSalesMultiRate3.Text = lblPurMultiRate3.Text;
                    lblSalesMultiRate4.Text = lblPurMultiRate4.Text;
                    lblSalesMultiRate5.Text = lblPurMultiRate5.Text;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        private void PopulateUserFields()
        {
            try
            {
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                SqlHelper sqlHelper = new SqlHelper();
                DataSet dsUserFields = sqlHelper.ExecuteProcedure("sp_GetUserFields", sqlParameters);
                if (dsUserFields.Tables.Count == 0) return;
                DataView dv = dsUserFields.Tables[0].DefaultView;
                
                dv.RowFilter = "id = 1";
                var entUserField1 = dv.ToTable();                
                if (entUserField1.Rows.Count >= 1)
                {
                    cmbUserField1.DataSource = entUserField1.AsEnumerable().Select(x=> new { name = x["name"] }).ToList();
                    cmbUserField1.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField1.SelectedIndex = -1;
                }

                dv.RowFilter = "id = 2";
                var entUserField2 = dv.ToTable();
                if (entUserField2.Rows.Count >= 1)
                {
                    cmbUserField2.DataSource = entUserField2.AsEnumerable().Select(x => new { name = x["name"] }).ToList();
                    cmbUserField2.DisplayMember = cmbUserField2.ValueMember = "name";
                    cmbUserField2.SelectedIndex = -1;
                }

                dv.RowFilter = "id = 3";
                var entUserField3 = dv.ToTable();
                if (entUserField3.Rows.Count >= 1)
                {
                    cmbUserField3.DataSource = entUserField3.AsEnumerable().Select(x => new { name = x["name"] }).ToList();
                    cmbUserField3.DisplayMember = cmbUserField3.ValueMember = "name";
                    cmbUserField3.SelectedIndex = -1;
                }

                dv.RowFilter = "id = 4";
                var entUserField4 = dv.ToTable();
                if (entUserField4.Rows.Count >= 1)
                {
                    cmbUserField4.DataSource = entUserField4.AsEnumerable().Select(x => new { name = x["name"] }).ToList();
                    cmbUserField4.DisplayMember = cmbUserField4.ValueMember = "name";
                    cmbUserField4.SelectedIndex = -1;
                }

                dv.RowFilter = "id = 5";
                var entUserField5 = dv.ToTable();
                if (entUserField5.Rows.Count >= 1)
                {
                    cmbUserField5.DataSource = entUserField5.AsEnumerable().Select(x => new { name = x["name"] }).ToList();
                    cmbUserField5.DisplayMember = cmbUserField5.ValueMember = "name";
                    cmbUserField5.SelectedIndex = -1;
                }

                dv.RowFilter = "id = 6";
                var entUserField6 = dv.ToTable();
                if (entUserField6.Rows.Count >= 1)
                {
                    cmbUserField6.DataSource = entUserField6.AsEnumerable().Select(x => new { name = x["name"] }).ToList();
                    cmbUserField6.DisplayMember = cmbUserField6.ValueMember = "name";
                    cmbUserField6.SelectedIndex = -1;
                }

                dv.RowFilter = "id = 7";
                var entUserField7 = dv.ToTable();
                if (entUserField7.Rows.Count >= 1)
                {
                    cmbUserField7.DataSource = entUserField7.AsEnumerable().Select(x => new { name = x["name"] }).ToList();
                    cmbUserField7.DisplayMember = cmbUserField7.ValueMember = "name";
                    cmbUserField7.SelectedIndex = -1;
                }

                dv.RowFilter = "id = 8";
                var entUserField8 = dv.ToTable();
                if (entUserField8.Rows.Count >= 1)
                {
                    cmbUserField8.DataSource = entUserField8.AsEnumerable().Select(x => new { name = x["name"] }).ToList();
                    cmbUserField8.DisplayMember = cmbUserField8.ValueMember = "name";
                    cmbUserField8.SelectedIndex = -1;
                }

                dv.RowFilter = "id = 9";
                var entUserField9 = dv.ToTable();
                if (entUserField9.Rows.Count >= 1)
                {
                    cmbUserField9.DataSource = entUserField9.AsEnumerable().Select(x => new { name = x["name"] }).ToList();
                    cmbUserField9.DisplayMember = cmbUserField9.ValueMember = "name";
                    cmbUserField9.SelectedIndex = -1;
                }

                dv.RowFilter = "id = 10";
                var entUserField10 = dv.ToTable();
                if (entUserField10.Rows.Count >= 1)
                {
                    cmbUserField10.DataSource = entUserField10.AsEnumerable().Select(x => new { name = x["name"] }).ToList();
                    cmbUserField10.DisplayMember = cmbUserField10.ValueMember = "name";
                    cmbUserField10.SelectedIndex = -1;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
		private void PopulateOpeningStockCombos()
		{
			try
			{
				//Multirate
				List<MultiRate> entMultirates = db.MultiRates.OrderBy(x => x.id).ToList();
				MultiRate defaultMultirate = new MultiRate();
				defaultMultirate.RateName = GlobalFunctions.strDefaultCaption;
				defaultMultirate.id = 0;
				entMultirates.Add(defaultMultirate);
				objLib.fnFillCombo(ref cmbOpenStockMultirate, entMultirates, "RateName", "id");

				//Depot
				int ibranchtype = (int)ENMVBranchType.Depot;
				List<Branch> entDepoBranches = aniHelper.GetBranchs((int)GlobalFunctions.LoginLocationID)
										.Where(x => x.FK_BranchType == ibranchtype).OrderBy(x => x.Name).ToList();
				objLib.fnFillCombo(ref cmbOpenStockDepo, entDepoBranches, "Name", "id");
			}
			catch(Exception)
			{
				throw;
			}
		}
        private void PopulateDiscountSlab(List<Slab> slabs)
        {
            try
            {
                List<Slab> entDiscountSlabs = slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.Discount).OrderBy(x => x.Name).ToList();
                Slab entDiscountSlab;
                entDiscountSlab = new Slab();
                entDiscountSlab.id = 0;
                entDiscountSlab.Name = MessageKeys.MsgNone;
                entDiscountSlabs.Insert(0, entDiscountSlab);
                objLib.fnFillCombo(ref cmbPurDiscount, entDiscountSlabs, "Name", "id");
                objLib.fnFillCombo(ref cmbSalesDiscount, entDiscountSlabs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateExciseDutySlab(List<Slab> slabs)
        {
            try
            {
                List<Slab> entExciseDutySlabs = slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.ExciseDuty).OrderBy(x => x.Name).ToList();
                Slab entExciseDutySlab;
                entExciseDutySlab = new Slab();
                entExciseDutySlab.id = 0;
                entExciseDutySlab.Name = MessageKeys.MsgNone;
                entExciseDutySlabs.Insert(0, entExciseDutySlab);
                objLib.fnFillCombo(ref cmbPurExciseDuty, entExciseDutySlabs, "Name", "id");
                objLib.fnFillCombo(ref cmbSalesExiceDuty, entExciseDutySlabs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateTax1Slab(List<Slab> slabs)
        {
            try
            {
                List<Slab> entTax1Slabs = slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX1).OrderBy(x => x.Name).ToList();
                Slab entTax1Slab;
                entTax1Slab = new Slab();
                entTax1Slab.id = 0;
                entTax1Slab.Name = MessageKeys.MsgNone;
                entTax1Slabs.Insert(0, entTax1Slab);
                objLib.fnFillCombo(ref cmbPurTax1, entTax1Slabs, "Name", "id");
                objLib.fnFillCombo(ref cmbSalesTax1, entTax1Slabs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateTax2Slab(List<Slab> slabs)
        {
            try
            {
                List<Slab> entTax2Slabs = slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX2).OrderBy(x => x.Name).ToList();
                Slab entTax2Slab;
                entTax2Slab = new Slab();
                entTax2Slab.id = 0;
                entTax2Slab.Name = MessageKeys.MsgNone;
                entTax2Slabs.Insert(0, entTax2Slab);
                objLib.fnFillCombo(ref cmbPurTax2, entTax2Slabs, "Name", "id");
                objLib.fnFillCombo(ref cmbSalesTax2, entTax2Slabs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateTax3Slab(List<Slab> slabs)
        {
            try
            {
                List<Slab> entTax3Slabs = slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX3).OrderBy(x => x.Name).ToList();
                Slab entTax3Slab;
                entTax3Slab = new Slab();
                entTax3Slab.id = 0;
                entTax3Slab.Name = MessageKeys.MsgNone;
                entTax3Slabs.Insert(0, entTax3Slab);
                objLib.fnFillCombo(ref cmbPurTax3, entTax3Slabs, "Name", "id");
                objLib.fnFillCombo(ref cmbSalesTax3, entTax3Slabs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateAddlTaxSlab(List<Slab> slabs)
        {
            try
            {
                List<Slab> entAdditionalTaxSlabs = slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.AdditionalTax).OrderBy(x => x.Name).ToList();
                Slab entAdditionalTaxSlab;
                entAdditionalTaxSlab = new Slab();
                entAdditionalTaxSlab.id = 0;
                entAdditionalTaxSlab.Name = MessageKeys.MsgNone;
                entAdditionalTaxSlabs.Insert(0, entAdditionalTaxSlab);
                objLib.fnFillCombo(ref cmbPurAddlTax, entAdditionalTaxSlabs, "Name", "id");
                objLib.fnFillCombo(ref cmbSalesAddlTax, entAdditionalTaxSlabs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateVATSlab(List<Slab> slabs)
        {
            try
            {
                entVATSlabs = slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.VAT).OrderBy(x => x.Name).ToList();
                Slab entVATSlab;
                entVATSlab = new Slab();
                entVATSlab.id = 0;
                entVATSlab.Name = MessageKeys.MsgNone;
                entVATSlabs.Insert(0, entVATSlab);
                objLib.fnFillCombo(ref cmbPurVAT, entVATSlabs, "Name", "id");
                objLib.fnFillCombo(ref cmbSalesVAT, entVATSlabs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateGSTSlab(List<Slab> slabs)
        {
            try
            {
                List<Slab> entGSTSlabs = slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.GST).OrderBy(x => x.Name).ToList();
                Slab entGSTSlab;
                entGSTSlab = new Slab();
                entGSTSlab.id = 0;
                entGSTSlab.Name = MessageKeys.MsgNone;
                entGSTSlabs.Insert(0, entGSTSlab);
                objLib.fnFillCombo(ref cmbPurGST, entGSTSlabs, "Name", "id");
                objLib.fnFillCombo(ref cmbSalesGST, entGSTSlabs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateTaxCombos()
        {
            try
            {
                List<Slab> slabs = db.Slabs.ToList();
                PopulateDiscountSlab(slabs);
                PopulateExciseDutySlab(slabs);
                PopulateTax1Slab(slabs);
                PopulateTax2Slab(slabs);
                PopulateTax3Slab(slabs);
                PopulateAddlTaxSlab(slabs);
                PopulateVATSlab(slabs);
                PopulateGSTSlab(slabs);
               
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SetSlabsCaption()
        {
            try
            {
                if (GlobalFunctions.LanguageCulture == "en-US")
                {
                    lblPurDiscount.Text = GlobalFunctions.strSlabDiscountName;
                    lblSalesDiscount.Text = GlobalFunctions.strSlabDiscountName;

                    lblPurExciseDuty.Text = GlobalFunctions.strSlabExciseDutyName;
                    lblSalesExciseDuty.Text = GlobalFunctions.strSlabExciseDutyName;

                    lblPurTax1.Text = GlobalFunctions.strSlabTAX1Name;
                    lblSalesTax1.Text = GlobalFunctions.strSlabTAX1Name;

                    lblPurTax2.Text = GlobalFunctions.strSlabTAX2Name;
                    lblSalesTax2.Text = GlobalFunctions.strSlabTAX2Name;

                    lblPurTax3.Text = GlobalFunctions.strSlabTAX3Name;
                    lblSalesTax3.Text = GlobalFunctions.strSlabTAX3Name;

                    lblPurAdditionalTax.Text = GlobalFunctions.strSlabAdditionalTaxName;
                    lblSalesAdditionalTax.Text = GlobalFunctions.strSlabAdditionalTaxName;

                    lblPurVAT.Text = MessageKeys.MsgPurchase + " " + GlobalFunctions.strSlabVATName;
                    lblSalesVAT.Text = MessageKeys.MsgSales + " " + GlobalFunctions.strSlabVATName;

                    lblPurGST.Text = GlobalFunctions.strSlabGSTName;
                    lblSalesGST.Text = GlobalFunctions.strSlabGSTName;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateCountry()
        {
            try
            {
                List<CurrencyHDR> currencyHDRs = db.CurrencyHDRs.OrderBy(x => x.Description).ToList();
                cmbCountry.DataSource = currencyHDRs;
                cmbCountry.DisplayMember = "Description";
                cmbCountry.ValueMember = "Code";

                col_Country.DataSource = new List<CurrencyHDR>(currencyHDRs);
                col_Country.DisplayMember = "Description";
                col_Country.ValueMember = "Description";
            }
            catch (Exception)
            {
                throw;
            }
        }
        private string GetLangSkill(Panel pnl)
        {
            foreach (Control item in pnl.Controls)
            {
                if ((item as RadioButton).Checked)
                    return (item as RadioButton).Text;
            }
            return "";
        }
        private void SetLangSkill(Panel pnl, string value)
        {
            foreach (Control item in pnl.Controls)
            {
                if ((item as RadioButton).Text == value)
                    (item as RadioButton).Checked = true;
            }
            
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtCode, MessageKeys.MsgEnterCode);
                tooltip.SetToolTip(txtProductName, MessageKeys.MsgEnterName);
                tooltip.SetToolTip(txtDescription, MessageKeys.MsgEnterDescription);
                tooltip.SetToolTip(cmbProductGroup, MessageKeys.MsgChooseProductGroup);
                tooltip.SetToolTip(btnNewGroup, MessageKeys.MsgCreateNew+" "+MessageKeys.MsgProductGroup+" "+"[F2]");
                tooltip.SetToolTip(txtHSNCode, MessageKeys.MsgEnterHSNCode);
                tooltip.SetToolTip(chkNonStockItem, MessageKeys.MsgEnableToConsiderTheProductAsNonStockItem);
                tooltip.SetToolTip(chkWeighingScale, MessageKeys.MsgEnableToConsiderTheProductAsWeighingScale);
                tooltip.SetToolTip(rbtActive, MessageKeys.MsgSetStatusAsActive);
                tooltip.SetToolTip(rbtInactive, MessageKeys.MsgSetStatusAsInactive);
                tooltip.SetToolTip(txtMinimum, MessageKeys.MsgEnterMinimumLimit);
                tooltip.SetToolTip(txtReOrder, MessageKeys.MsgEnterReorderLimit);
                tooltip.SetToolTip(txtMaximum, MessageKeys.MsgEnterMaximumLimit);
                tooltip.SetToolTip(txtPurchaseRate, MessageKeys.MsgEnterPurchaseRate);
                tooltip.SetToolTip(chkUsedByProfit, MessageKeys.MsgEnableToCalculateSalesRateBasedOnProfitPercAndAmountCorrespondingToPurchaseRate);
                tooltip.SetToolTip(txtProfitPerc, MessageKeys.MsgEnterProfitPercForCalculatingSalesRate);
                tooltip.SetToolTip(txtProfitAmount, MessageKeys.MsgEnterProfitAmountForCalculatingSalesRate);
                tooltip.SetToolTip(txtSalesRate, MessageKeys.MsgEnterSalesRate);
                tooltip.SetToolTip(txtMRP, MessageKeys.MsgEnterMaximumRetailPrice);
                tooltip.SetToolTip(txtMinSalesRate, MessageKeys.MsgEnterMinimumSalesRate);
                tooltip.SetToolTip(txtBaseUnit, MessageKeys.MsgEnter+" "+MessageKeys.MsgBaseUnit);
                tooltip.SetToolTip(txtUnit1, MessageKeys.MsgEnterAdditionalUnitName);
                tooltip.SetToolTip(txtRevCF1, MessageKeys.MsgEnterPackingValueCorrespondingToBaseUnit);
                tooltip.SetToolTip(txtCF1, MessageKeys.MsgEnterCfValueCorrespondingToBaseUnit);
                tooltip.SetToolTip(txtPurRate1, MessageKeys.MsgEnterAdditionalUnitPurchaseRate);
                tooltip.SetToolTip(txtSalesRate1, MessageKeys.MsgEnterAdditionalUnitSalesRate);
                tooltip.SetToolTip(txtUnit2, MessageKeys.MsgEnterAdditionalUnitName);
                tooltip.SetToolTip(txtRevCF2, MessageKeys.MsgEnterPackingValueCorrespondingToBaseUnit);
                tooltip.SetToolTip(txtCF2, MessageKeys.MsgEnterCfValueCorrespondingToBaseUnit);
                tooltip.SetToolTip(txtPurRate2, MessageKeys.MsgEnterAdditionalUnitPurchaseRate);
                tooltip.SetToolTip(txtSalesRate2, MessageKeys.MsgEnterAdditionalUnitSalesRate);
                tooltip.SetToolTip(txtUnit3, MessageKeys.MsgEnterAdditionalUnitName);
                tooltip.SetToolTip(txtRevCF3, MessageKeys.MsgEnterPackingValueCorrespondingToBaseUnit);
                tooltip.SetToolTip(txtCF3, MessageKeys.MsgEnterCfValueCorrespondingToBaseUnit);
                tooltip.SetToolTip(txtPurRate3, MessageKeys.MsgEnterAdditionalUnitPurchaseRate);
                tooltip.SetToolTip(txtSalesRate3, MessageKeys.MsgEnterAdditionalUnitSalesRate);
                tooltip.SetToolTip(txtUnit4, MessageKeys.MsgEnterAdditionalUnitName);
                tooltip.SetToolTip(txtRevCF4, MessageKeys.MsgEnterPackingValueCorrespondingToBaseUnit);
                tooltip.SetToolTip(txtCF4, MessageKeys.MsgEnterCfValueCorrespondingToBaseUnit);
                tooltip.SetToolTip(txtPurRate4, MessageKeys.MsgEnterAdditionalUnitPurchaseRate);
                tooltip.SetToolTip(txtSalesRate4, MessageKeys.MsgEnterAdditionalUnitSalesRate);
                tooltip.SetToolTip(cmbPurchaseUnit, MessageKeys.MsgChoose+" "+MessageKeys.MsgDefault+" "+MessageKeys.MsgPurchaseUnit);
                tooltip.SetToolTip(cmbSalesUnit,  MessageKeys.MsgChoose+" "+MessageKeys.MsgDefault+" "+MessageKeys.MsgSalesUnit);
				tooltip.SetToolTip(cmbReportUnit1, MessageKeys.MsgChoose + " " + MessageKeys.MsgFirstUnitInReport);
				tooltip.SetToolTip(cmbReportUnit2, MessageKeys.MsgChoose + " " + MessageKeys.MsgSecondUnitInReport);
                tooltip.SetToolTip(cmbOtherUnit1, MessageKeys.MsgChoose + " " + MessageKeys.MsgFirstOtherUnitInTransaction);
                tooltip.SetToolTip(cmbOtherUnit2, MessageKeys.MsgChoose + " " + MessageKeys.MsgSecondOtherUnitInTransaction);
                tooltip.SetToolTip(txtPurMulRate1, MessageKeys.MsgEnterPurchaseMultiRate1CorrespondingToBaseUnit);
                tooltip.SetToolTip(txtPurMulRate2, MessageKeys.MsgEnterPurchaseMultiRate2CorrespondingToBaseUnit);
                tooltip.SetToolTip(txtPurMulRate3, MessageKeys.MsgEnterPurchaseMultiRate3CorrespondingToBaseUnit);
                tooltip.SetToolTip(txtPurMulRate4, MessageKeys.MsgEnterPurchaseMultiRate4CorrespondingToBaseUnit);
                tooltip.SetToolTip(txtSalesMulRate1, MessageKeys.MsgEnterSalesMultiRate1CorrespondingToBaseUnit);
                tooltip.SetToolTip(txtSalesMulRate2, MessageKeys.MsgEnterSalesMultiRate2CorrespondingToBaseUnit);
                tooltip.SetToolTip(txtSalesMulRate3, MessageKeys.MsgEnterSalesMultiRate3CorrespondingToBaseUnit);
                tooltip.SetToolTip(txtSalesMulRate4, MessageKeys.MsgEnterSalesMultiRate4CorrespondingToBaseUnit);
                tooltip.SetToolTip(cmbPurDiscount, MessageKeys.MsgChooseDiscountSlabForPurchase);
                tooltip.SetToolTip(cmbSalesDiscount, MessageKeys.MsgChooseDiscountSlabForSales);
                tooltip.SetToolTip(cmbPurExciseDuty, MessageKeys.MsgChooseExciseDutySlabForPurchase);
                tooltip.SetToolTip(cmbSalesExiceDuty, MessageKeys.MsgChooseExciseDutySlabForSales);
                tooltip.SetToolTip(cmbPurTax1, MessageKeys.MsgChooseTax1SlabForPurchase);
                tooltip.SetToolTip(cmbSalesTax1, MessageKeys.MsgChooseTax1SlabForSales);
                tooltip.SetToolTip(cmbPurTax2, MessageKeys.MsgChooseTax2SlabForPurchase);
                tooltip.SetToolTip(cmbSalesTax2, MessageKeys.MsgChooseTax2SlabForSales);
                tooltip.SetToolTip(cmbPurTax3, MessageKeys.MsgChooseTax3SlabForPurchase);
                tooltip.SetToolTip(cmbSalesTax3, MessageKeys.MsgChooseTax3SlabForSales);
                tooltip.SetToolTip(cmbPurAddlTax, MessageKeys.MsgChooseAdditionalTaxSlabForPurchase);
                tooltip.SetToolTip(cmbSalesAddlTax, MessageKeys.MsgChooseAdditionalTaxSlabForSales);
                tooltip.SetToolTip(cmbPurVAT, MessageKeys.MsgChooseVATSlabForPurchase);
                tooltip.SetToolTip(cmbSalesVAT, MessageKeys.MsgChooseVATSlabForSales);
                tooltip.SetToolTip(cmbPurGST, MessageKeys.MsgChooseGSTSlabForPurchase);
                tooltip.SetToolTip(cmbSalesGST, MessageKeys.MsgChooseGSTSlabForSales);
                tooltip.SetToolTip(cmbUserField1, MessageKeys.MsgEnter + " " + MessageKeys.MsgUserField1);
                tooltip.SetToolTip(cmbUserField2, MessageKeys.MsgEnter + " " + MessageKeys.MsgUserField2);
                tooltip.SetToolTip(cmbUserField3, MessageKeys.MsgEnter + " " + MessageKeys.MsgUserField3);
                tooltip.SetToolTip(cmbUserField4, MessageKeys.MsgEnter + " " + MessageKeys.MsgUserField4);
                tooltip.SetToolTip(cmbUserField5, MessageKeys.MsgEnter + " " + MessageKeys.MsgUserFields);
                tooltip.SetToolTip(cmbUserField6, MessageKeys.MsgEnter + " " + MessageKeys.MsgUserFields);
                tooltip.SetToolTip(cmbUserField7, MessageKeys.MsgEnter + " " + MessageKeys.MsgUserFields);
                tooltip.SetToolTip(cmbUserField8, MessageKeys.MsgEnter + " " + MessageKeys.MsgUserFields);
                tooltip.SetToolTip(cmbUserField9, MessageKeys.MsgEnter + " " + MessageKeys.MsgUserFields);
                tooltip.SetToolTip(cmbUserField10, MessageKeys.MsgEnter + " " + MessageKeys.MsgUserFields);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadSettings()
        {
            try
            {
                m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
                txtMinimum.Format = m_NumberFormat;
                txtMaximum.Format = m_NumberFormat;
                txtReOrder.Format = m_NumberFormat;

                string sRateFormat = m_NumberFormat; // may change in future
                txtPurchaseRate.Format = sRateFormat;
                txtVATPurchaseRate.Format = sRateFormat;
                txtWAC.Format = sRateFormat;
                txtWeight.Format = m_NumberFormat;
                txtProfitPerc.Format = m_NumberFormat;
                txtProfitAmount.Format = sRateFormat;
                txtSalesRate.Format = sRateFormat;
                txtVATSalesRate.Format = sRateFormat;
                txtMRP.Format = sRateFormat;
                txtMinSalesRate.Format = sRateFormat;
                txtPurRate1.Format = sRateFormat;
                txtPurRate2.Format = sRateFormat;
                txtPurRate3.Format = sRateFormat;
                txtPurRate4.Format = sRateFormat;
                txtSalesRate1.Format = sRateFormat;
                txtSalesRate2.Format = sRateFormat;
                txtSalesRate3.Format = sRateFormat;
                txtSalesRate4.Format = sRateFormat;
                txtPurMulRate1.Format = sRateFormat;
                txtPurMulRate2.Format = sRateFormat;
                txtPurMulRate3.Format = sRateFormat;
                txtPurMulRate4.Format = sRateFormat;
                txtPurMulRate5.Format = sRateFormat;
                txtSalesMulRate1.Format = sRateFormat;
                txtSalesMulRate2.Format = sRateFormat;
                txtSalesMulRate3.Format = sRateFormat;
                txtSalesMulRate4.Format = sRateFormat;
                txtSalesMulRate5.Format = sRateFormat;
                txtCF1.Format = txtCF2.Format = txtCF3.Format = txtCF4.Format = "N8";
                txtRevCF1.Format = txtRevCF2.Format = txtRevCF3.Format = txtRevCF4.Format = "N8";
				txtOpenStockQty.Format = m_NumberFormat;
				txtOpenStockRate.Format = m_NumberFormat;
                txtBodyHeight.Format = txtBodyWeight.Format = m_NumberFormat;
                col_UnitPurchaseRate.DefaultCellStyle.Format = m_NumberFormat;
                col_UnitSalesRate.DefaultCellStyle.Format = m_NumberFormat;

                lblUserField1.Text = GlobalFunctions.UserField1Caption;
				lblUserField2.Text = GlobalFunctions.UserField2Caption;
				lblUserField3.Text = GlobalFunctions.UserField3Caption;
				lblUserField4.Text = GlobalFunctions.UserField4Caption;
                lblUserField5.Text = GlobalFunctions.UserField5Caption;
                lblUserField6.Text = GlobalFunctions.UserField6Caption;
                lblUserField7.Text = GlobalFunctions.UserField7Caption;
                lblUserField8.Text = GlobalFunctions.UserField8Caption;
                lblUserField9.Text = GlobalFunctions.UserField9Caption;
                lblUserField10.Text = GlobalFunctions.UserField10Caption;

                m_UserFieldCount = GlobalFunctions.strProductUserFieldCount.ToInt32();

                lblUserField1.Visible = cmbUserField1.Visible = lblColon1.Visible = m_UserFieldCount >= 1;
                lblUserField2.Visible = cmbUserField2.Visible = lblColon2.Visible = m_UserFieldCount >= 2;
                lblUserField3.Visible = cmbUserField3.Visible = lblColon3.Visible = m_UserFieldCount >= 3;
                lblUserField4.Visible = cmbUserField4.Visible = lblColon4.Visible = m_UserFieldCount >= 4;
                lblUserField5.Visible = cmbUserField5.Visible = lblColon5.Visible = m_UserFieldCount >= 5;
                lblUserField6.Visible = cmbUserField6.Visible = lblColon6.Visible = m_UserFieldCount >= 6;
                lblUserField7.Visible = cmbUserField7.Visible = lblColon7.Visible = m_UserFieldCount >= 7;
                lblUserField8.Visible = cmbUserField8.Visible = lblColon8.Visible = m_UserFieldCount >= 8;
                lblUserField9.Visible = cmbUserField9.Visible = lblColon9.Visible = m_UserFieldCount >= 9;
                lblUserField10.Visible = cmbUserField10.Visible = lblColon10.Visible = m_UserFieldCount >= 10;
                

                lblOpenStockUserType1.Text = GlobalFunctions.UserType1Caption;
                lblOpenStockUserType2.Text = GlobalFunctions.UserType2Caption;
                lblOpenStockUserType3.Text = GlobalFunctions.UserType3Caption;
                lblOpenStockUserType4.Text = GlobalFunctions.UserType4Caption;

                lblWAC.Visible = txtWAC.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.WAC);
                chkserialized.Visible = GlobalFunctions.blnSerialNumberTracking;
                chkfavouriteitem.Visible = chkWeighingScale.Visible = GlobalFunctions.blnEnablePOS;
                iDefaultDepo = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultDepo).Single().Value.toInt32();
                iDefaultPurchaseVATSlab = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultPurchaseVATSlab).Single().Value.toInt32();
                iDefaultSalesVATSlab = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesVATSlab).Single().Value.toInt32();

                if(GlobalFunctions.blnManpowerSupplyManagement)
                {
                    lblInternationalBarcode.Visible = txtInterBarcode.Visible = btnGenBarcode0.Visible = false;
                    btnProductRates.Text = "   Personal Info";
                    lblPurchaseRate.Text = "Salary :";
                    grpProfit.Visible = lblProductRates.Visible = button3.Visible = chkUsedByProfit.Visible
                        = false;
                }

                lblSubGroup.Visible = cmbProductSubGroup.Visible = btnNewSubGroup.Visible
                        = lblCategory.Visible = cmbProductCategory.Visible = btnNewCategory.Visible
                        = GlobalFunctions.blnSubGroupandCategoryinProduct;
                lblBrand.Visible = cmbProductBrand.Visible = btnNewBrand.Visible
                        = GlobalFunctions.blnBrandinProduct;
                llblStockLevel.Visible = btnSeperator2.Visible
                    = lblMinimum.Visible = txtMinimum.Visible
                    = lblReOrder.Visible = txtReOrder.Visible
                    = lblMaximum.Visible = txtMaximum.Visible
                    = GlobalFunctions.blnStockLevelsinProduct;

                


            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateDepot()
        {
            m_StockLevel = new List<Branch>();
            m_StockLevel = db.Branches.Where(x => x.FK_BranchType == (int)ENMVBranchType.Depot).ToList();
            DataGridViewComboBoxColumn combo = (DataGridViewComboBoxColumn)dgStockLevel.Columns[0];
            combo.Items.Clear();
            combo.DisplayMember = "Name";
            combo.ValueMember = "id";
            combo.DataSource = m_StockLevel;
        }
	    #endregion

	    #region Form Events
        private void cmbProductGroup_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbProductGroup.SelectedValue != null && GlobalFunctions.blnGST)
                {
                    int _GroupID = cmbProductGroup.SelectedValue.ToInt32();
                    txtHSNCode.Text = db.ProductGroups.Where(x => x.id == _GroupID).SingleOrDefault().HSNCode;
                }
                if(!loadingGroup)
                    PopulateProductSubGroups();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtsuppliersearch_TextChanged(object sender, EventArgs e)
        {
            m_ProductSupplierMapps.DefaultView.RowFilter = "Code like '%" + txtsuppliersearch.Text + "%' or Name like '%" + txtsuppliersearch.Text + "%'";
        }
        private void cmbProductGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
        private void chkWeighingScale_CheckedChanged(object sender, EventArgs e)
        {
            if (chkWeighingScale.Checked)
            {
                chksensescale.Visible = lblWeighjingScaleMethod.Visible = cmbWeighMethod.Visible = lblPLUNo.Visible = txtPLUNo.Visible = true;
            }
            else
            {
                chksensescale.Visible = lblWeighjingScaleMethod.Visible = cmbWeighMethod.Visible = lblPLUNo.Visible = txtPLUNo.Visible = false;
            }
        }
        private void txtMaximum_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Shift == false && e.KeyCode == Keys.Return)
            {
                e.Handled = true;
                SelectButtonProductRates();
                tabProducts.SelectedTab = tabProductRates;
                txtPurchaseRate.Focus();
            }
        }
		private void cmbReportUnit2_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if(e.Shift == false && e.KeyCode == Keys.Return)
				{
					tabProducts.SelectedIndex = (tabProducts.SelectedIndex + 1) % tabProducts.TabCount;
					if(tabProducts.SelectedIndex == 0)
					{
						e.Handled = true;
						SaveClick();
					}
				}
			}
			catch(Exception)
			{
				throw;
			}
		}
        private void txtProfitPerc_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (chkUsedByProfit.Checked == true && txtProfitPerc.isValueChanged)
                {
                    CalcProfitAmountFromPerc();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtProfitAmount_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (chkUsedByProfit.Checked == true && txtProfitAmount.isValueChanged)
                {
                    CalcProfitPercFromAmount();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSalesRate_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (chkUsedByProfit.Checked == true && txtSalesRate.isValueChanged)
                {
                    CalcProfitAmountfromSaleRate();
                }

                CalcVATPurchaseAndSalesRate(sender as TextBoxExt);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtPurchaseRate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                CalculateAddlnUnitPurchaseAndSalesRates();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSalesRate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                CalculateAddlnUnitPurchaseAndSalesRates();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtPurchaseRate_Validated(object sender, EventArgs e)
        {
            if (txtPurchaseRate.isValueChanged && btnOpeningStock.Visible )
            {
                txtOpenStockRate.Value = txtPurchaseRate.Value;
            }
        }
        private void txtSalesRate_Validated(object sender, EventArgs e)
        {
            try
            {
                TextBoxExt txt = sender as TextBoxExt;
                if (txt.isValueChanged && txtMRP.Value < txtSalesRate.Value)
                {
                    txtMRP.Value = txtSalesRate.Value;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtCF1_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (txtCF1.isValueChanged)
                {
                    if (txtCF1.Value == 0)
                    {
                        txtRevCF1.Value = 0;
                    }
                    else
                    {
                        txtRevCF1.Value = 1 / txtCF1.Value;
                    }
                    CalculateAddlnUnitPurchaseAndSalesRates();
                }
            }
            catch (Exception)
            {
                throw;
            }
		}
        private void txtRevCF1_Leave(object sender, EventArgs e)
        {
            CalculateInitialAddlnUnitPurchaseAndSalesRatesUnitwise();
        }
        private void txtCF1_Leave(object sender, EventArgs e)
        {
            CalculateInitialAddlnUnitPurchaseAndSalesRatesUnitwise();
        }
        private void txtRevCF2_Leave(object sender, EventArgs e)
        {
            CalculateInitialAddlnUnitPurchaseAndSalesRatesUnitwise();
        }
        private void txtCF2_Leave(object sender, EventArgs e)
        {
            CalculateInitialAddlnUnitPurchaseAndSalesRatesUnitwise();
        }
        private void txtRevCF3_Leave(object sender, EventArgs e)
        {
            CalculateInitialAddlnUnitPurchaseAndSalesRatesUnitwise();
        }
        private void txtCF3_Leave(object sender, EventArgs e)
        {
            CalculateInitialAddlnUnitPurchaseAndSalesRatesUnitwise();
        }
        private void txtRevCF4_Leave(object sender, EventArgs e)
        {
            CalculateInitialAddlnUnitPurchaseAndSalesRatesUnitwise();
        }
        private void txtCF4_Leave(object sender, EventArgs e)
        {
            CalculateInitialAddlnUnitPurchaseAndSalesRatesUnitwise();
        }
		private void txtRevCF1_KeyUp(object sender, KeyEventArgs e)
		{
            try
            {
                if (txtRevCF1.isValueChanged)
                {
                    if (txtRevCF1.Value == 0)
                    {
                        txtCF1.Value = 0;
                    }
                    else
                    {
                        txtCF1.Value = 1 / txtRevCF1.Value;
                    }
                    CalculateAddlnUnitPurchaseAndSalesRates();
                }
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void txtCF2_KeyUp(object sender, KeyEventArgs e)
		{
            try
            {
                if (txtCF2.isValueChanged)
                {
                    if (txtCF2.Value == 0)
                    {
                        txtRevCF2.Value = 0;
                    }
                    else
                    {
                        txtRevCF2.Value = 1 / txtCF2.Value;
                    }
                    CalculateAddlnUnitPurchaseAndSalesRates();
                }
            }
            catch (Exception)
            {
                throw;
            }
		}
        private void txtRevCF2_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (txtRevCF2.isValueChanged)
                {
                    if (txtRevCF2.Value == 0)
                    {
                        txtCF2.Value = 0;
                    }
                    else
                    {
                        txtCF2.Value = 1 / txtRevCF2.Value;
                    }
                    CalculateAddlnUnitPurchaseAndSalesRates();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
		private void txtCF3_KeyUp(object sender, KeyEventArgs e)
		{
            try
            {
                if (txtCF3.isValueChanged)
                {
                    if (txtCF3.Value == 0)
                    {
                        txtRevCF3.Value = 0;
                    }
                    else
                    {
                        txtRevCF3.Value = 1 / txtCF3.Value;
                    }
                    CalculateAddlnUnitPurchaseAndSalesRates();
                }
            }
            catch (Exception)
            {
                throw;
            }
		}
        private void txtRevCF3_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (txtRevCF3.isValueChanged)
                {
                    if (txtRevCF3.Value == 0)
                    {
                        txtCF3.Value = 0;
                    }
                    else
                    {
                        txtCF3.Value = 1 / txtRevCF3.Value;
                    }
                    CalculateAddlnUnitPurchaseAndSalesRates();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
		private void txtCF4_KeyUp(object sender, KeyEventArgs e)
		{
            try
            {
                if (txtCF4.isValueChanged)
                {
                    if (txtCF4.Value == 0)
                    {
                        txtRevCF4.Value = 0;
                    }
                    else
                    {
                        txtRevCF4.Value = 1 / txtCF4.Value;
                    }
                    CalculateAddlnUnitPurchaseAndSalesRates();
                }
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void txtRevCF4_KeyUp(object sender, KeyEventArgs e)
		{
            try
            {
                if (txtRevCF4.isValueChanged)
                {
                    if (txtRevCF4.Value == 0)
                    {
                        txtCF4.Value = 0;
                    }
                    else
                    {
                        txtCF4.Value = 1 / txtRevCF4.Value;
                    }
                    CalculateAddlnUnitPurchaseAndSalesRates();
                }
            }
            catch (Exception)
            {
                throw;
            }
		}
        
        private void txtUnit1_Validated(object sender, EventArgs e)
		{
            try
            {
                FillDefaultUnitAndOpenStkUnitCombos();
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void txtCF1_Validated(object sender, EventArgs e)
		{
            try
            {
                FillDefaultUnitAndOpenStkUnitCombos();
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void txtRevCF1_Validated(object sender, EventArgs e)
		{
            try
            {
                FillDefaultUnitAndOpenStkUnitCombos();
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void txtUnit2_Validated(object sender, EventArgs e)
		{
            try
            {
                FillDefaultUnitAndOpenStkUnitCombos();
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void txtCF2_Validated(object sender, EventArgs e)
		{
            try
            {
                FillDefaultUnitAndOpenStkUnitCombos();
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void txtRevCF2_Validated(object sender, EventArgs e)
		{
            try
            {
                FillDefaultUnitAndOpenStkUnitCombos();
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void txtUnit3_Validated(object sender, EventArgs e)
		{
            try
            {
                FillDefaultUnitAndOpenStkUnitCombos();
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void txtCF3_Validated(object sender, EventArgs e)
		{
            try
            {
                FillDefaultUnitAndOpenStkUnitCombos();
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void txtRevCF3_Validated(object sender, EventArgs e)
		{
            try
            {
                FillDefaultUnitAndOpenStkUnitCombos();
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void txtUnit4_Validated(object sender, EventArgs e)
		{
            try
            {
                FillDefaultUnitAndOpenStkUnitCombos();
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void txtCF4_Validated(object sender, EventArgs e)
		{
            try
            {
                FillDefaultUnitAndOpenStkUnitCombos();
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void txtRevCF4_Validated(object sender, EventArgs e)
		{
            try
            {
                FillDefaultUnitAndOpenStkUnitCombos();
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void tvMenu_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
		{
            try
            {
                if (e.Button == System.Windows.Forms.MouseButtons.Left)
                {
                    if (e.Node.ForeColor == Color.Blue)
                    {
                        Product product = (Product)e.Node.Tag;
                        if (product != null)
                        {

                            if (GlobalFunctions.blnLoginUserWiseProductGroup && !GlobalFunctions.blnIsAdmin
                                    && db.LoginUserProductGroupMapps.Any(x => x.FK_UserID == GlobalFunctions.LoginUserID))
                            {
                                var res = (from gr in db.ProductGroups
                                           join mapp in db.LoginUserProductGroupMapps
                                           on gr.id equals mapp.FK_ProductGroupID
                                           join prd in db.Products on gr.id equals prd.FK_ProductGroupID
                                           where prd.id == product.id
                                           && mapp.FK_UserID == GlobalFunctions.LoginUserID
                                           select gr
                                           ).ToList();
                                if (!res.Any())
                                {
                                    NewClick();

                                    errProvider.SetError(txtCode, "You don't have any previlege to edit this product!");
                                    return;
                                }
                            }

                            ReLoadData(product.id);
                            this.onPopulate();
                            this.AfterOnPopulate();
                        }
                    }
                }
                else if (e.Button == System.Windows.Forms.MouseButtons.Right)
                {
                    ContextMenu cm = CreateContextMenu(e.Node);
                    cm.Show(tvMenu, e.Location);
                }
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void chkUsedByProfit_CheckedChanged(object sender, EventArgs e)
		{
            try
            {
                grpProfit.Enabled = chkUsedByProfit.Checked;
                if (chkUsedByProfit.Checked == false)
                {
                    txtProfitPerc.Text = "";
                    txtProfitAmount.Text = "";
                }
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void btnProductRates_Click(object sender, EventArgs e)
		{
            try
            {
                tabProducts.SelectedTab = tabProductRates;
                SelectButtonProductRates();
                txtPurchaseRate.Focus();
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void btnUnit_Click(object sender, EventArgs e)
		{
            try
            {
                tabProducts.SelectedTab = tabUnits;
                SelectButtonUnits();
                txtBaseUnit.Focus();
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void btnMultiRates_Click(object sender, EventArgs e)
		{
            try
            {
                tabProducts.SelectedTab = tabMultiRate;
                SelectButtonMultiRates();
                txtPurMulRate1.Focus();
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void btnSlabs_Click(object sender, EventArgs e)
		{
            try
            {
                tabProducts.SelectedTab = tabSlabs;
                SelectButtonSlabs();
            }
            catch (Exception)
            {
                throw;
            }
		}
        private void btnUserField_Click(object sender, EventArgs e)
        {
            try
            {
                tabProducts.SelectedTab = tabUserFields;
                SelectButtonUserFields();
                cmbUserField1.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
		private void btnOpeningStock_Click(object sender, EventArgs e)
		{
			try
			{
				tabProducts.SelectedTab = tabOpeningStock;
				SelectButtonOpeningStock();
				dtpOpenStockDate.Focus();
			}
			catch(Exception)
			{
				throw;
			}
		}
        private void btnDeptStockLevelStock_Click(object sender, EventArgs e)
        {
            try
            {
                tabProducts.SelectedTab = tabStockLevel;
                SelectButtonDepotStockLevel();
                dgStockLevel.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            try
            {
                tabProducts.SelectedTab = tabSupplier;
                SelectButtonSupplier();
                dgProductSupplier.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtMinSalesRate_KeyDown(object sender, KeyEventArgs e)
		{
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    tabProducts.SelectedIndex = (tabProducts.SelectedIndex + 1) % tabProducts.TabCount;
                    if (tabProducts.SelectedIndex == 0)
                    {
                        e.Handled = true;
                        SaveClick();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
		}
        private void txtBaseUnit_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    tabProducts.SelectedIndex = (tabProducts.SelectedIndex - 1) % tabProducts.TabCount;
                    e.Handled = true;
                    txtMinSalesRate.Focus();
                }
                
            }
            catch (Exception)
            {
                throw;
            }
        }
		private void cmbSalesUnit_KeyDown(object sender, KeyEventArgs e)
		{
            
		}
        private void txtPurMulRate1_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    tabProducts.SelectedIndex = (tabProducts.SelectedIndex - 1) % tabProducts.TabCount;
                    if (tabProducts.SelectedTab == tabUnits)
                    {
                        e.Handled = true;
                        cmbReportUnit2.Focus();
                    }
                    else if (tabProducts.SelectedTab == tabProductRates)
                    {
                        e.Handled = true;
                        txtMinSalesRate.Focus();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSalesMulRate5_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    tabProducts.SelectedIndex = (tabProducts.SelectedIndex + 1) % tabProducts.TabCount;
                    if (tabProducts.SelectedIndex == 0)
                    {
                        e.Handled = true;
                        SaveClick();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbPurDiscount_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    tabProducts.SelectedIndex = (tabProducts.SelectedIndex - 1) % tabProducts.TabCount;
                    if (tabProducts.SelectedTab == tabMultiRate)
                    {
                        e.Handled = true;
                        txtSalesMulRate4.Focus();
                    }
                    else if (tabProducts.SelectedTab == tabUnits)
                    {
                        e.Handled = true;
                        cmbReportUnit2.Focus();
                    }
                    else if (tabProducts.SelectedTab == tabProductRates)
                    {
                        e.Handled = true;
                        txtMinSalesRate.Focus();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbSalesDiscount_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!cmbSalesExiceDuty.Enabled && !cmbSalesTax1.Enabled && !cmbSalesTax2.Enabled && !cmbSalesTax3.Enabled
                    && !cmbSalesAddlTax.Enabled && !cmbSalesVAT.Enabled && !cmbSalesGST.Enabled 
                    && e.Shift == false && e.KeyCode == Keys.Return)
                {
                    tabProducts.SelectedIndex = (tabProducts.SelectedIndex + 1) % tabProducts.TabCount;
                    if (tabProducts.SelectedIndex == 0)
                    {
                        e.Handled = true;
                        SaveClick();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbPurExciseDuty_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!cmbPurDiscount.Enabled &&  e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    tabProducts.SelectedIndex = (tabProducts.SelectedIndex - 1) % tabProducts.TabCount;
                    if (tabProducts.SelectedTab == tabMultiRate)
                    {
                        e.Handled = true;
                        txtSalesMulRate4.Focus();
                    }
                    else if (tabProducts.SelectedTab == tabUnits)
                    {
                        e.Handled = true;
						cmbReportUnit2.Focus();
                    }
                    else if (tabProducts.SelectedTab == tabProductRates)
                    {
                        e.Handled = true;
                        txtMinSalesRate.Focus();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbSalesExiceDuty_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!cmbSalesTax1.Enabled && !cmbSalesTax2.Enabled && !cmbSalesTax3.Enabled
                     && !cmbSalesAddlTax.Enabled && !cmbSalesVAT.Enabled && !cmbSalesGST.Enabled
                     && e.Shift == false && e.KeyCode == Keys.Return)
                {
                    tabProducts.SelectedIndex = (tabProducts.SelectedIndex + 1) % tabProducts.TabCount;
                    if (tabProducts.SelectedIndex == 0)
                    {
                        e.Handled = true;
                        SaveClick();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbPurTax1_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!cmbPurExciseDuty.Enabled && !cmbPurDiscount.Enabled && e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    tabProducts.SelectedIndex = (tabProducts.SelectedIndex - 1) % tabProducts.TabCount;
                    if (tabProducts.SelectedTab == tabMultiRate)
                    {
                        e.Handled = true;
                        txtSalesMulRate4.Focus();
                    }
                    else if (tabProducts.SelectedTab == tabUnits)
                    {
                        e.Handled = true;
						cmbReportUnit2.Focus();
                    }
                    else if (tabProducts.SelectedTab == tabProductRates)
                    {
                        e.Handled = true;
                        txtMinSalesRate.Focus();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbSalesTax1_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!cmbSalesTax2.Enabled && !cmbSalesTax3.Enabled && !cmbSalesAddlTax.Enabled &&
                    !cmbSalesVAT.Enabled && !cmbSalesGST.Enabled && e.Shift == false && e.KeyCode == Keys.Return)
                {
                    tabProducts.SelectedIndex =(tabProducts.SelectedIndex + 1) % tabProducts.TabCount;
                    if (tabProducts.SelectedIndex == 0)
                    {
                        e.Handled = true;
                        SaveClick();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbPurTax2_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!cmbPurTax1.Enabled && !cmbPurExciseDuty.Enabled && !cmbPurDiscount.Enabled
                    && e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    tabProducts.SelectedIndex = (tabProducts.SelectedIndex - 1) % tabProducts.TabCount;
                    if (tabProducts.SelectedTab == tabMultiRate)
                    {
                        e.Handled = true;
                        txtSalesMulRate4.Focus();
                    }
                    else if (tabProducts.SelectedTab == tabUnits)
                    {
                        e.Handled = true;
						cmbReportUnit2.Focus();
                    }
                    else if (tabProducts.SelectedTab == tabProductRates)
                    {
                        e.Handled = true;
                        txtMinSalesRate.Focus();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbSalesTax2_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!cmbSalesTax3.Enabled && !cmbSalesAddlTax.Enabled && !cmbSalesVAT.Enabled && !cmbSalesGST.Enabled 
                    && e.Shift == false && e.KeyCode == Keys.Return)
                {
                    tabProducts.SelectedIndex =(tabProducts.SelectedIndex + 1) % tabProducts.TabCount;
                    if (tabProducts.SelectedIndex == 0)
                    {
                        e.Handled = true;
                        SaveClick();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbPurTax3_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!cmbPurTax2.Enabled && !cmbPurTax1.Enabled && !cmbPurExciseDuty.Enabled  
                    && !cmbPurDiscount.Enabled && e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    tabProducts.SelectedIndex = (tabProducts.SelectedIndex - 1) % tabProducts.TabCount;
                    if (tabProducts.SelectedTab == tabMultiRate)
                    {
                        e.Handled = true;
                        txtSalesMulRate4.Focus();
                    }
                    else if (tabProducts.SelectedTab == tabUnits)
                    {
                        e.Handled = true;
						cmbReportUnit2.Focus();
                    }
                    else if (tabProducts.SelectedTab == tabProductRates)
                    {
                        e.Handled = true;
                        txtMinSalesRate.Focus();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbSalesTax3_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!cmbSalesAddlTax.Enabled && !cmbSalesVAT.Enabled && !cmbSalesGST.Enabled 
                    && e.Shift == false && e.KeyCode == Keys.Return)
                {
                    tabProducts.SelectedIndex =(tabProducts.SelectedIndex + 1) % tabProducts.TabCount;
                    if (tabProducts.SelectedIndex == 0)
                    {
                        e.Handled = true;
                        SaveClick();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbPurAddlTax_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!cmbPurTax3.Enabled && !cmbPurTax2.Enabled && !cmbPurTax1.Enabled && !cmbPurExciseDuty.Enabled
                    && !cmbPurDiscount.Enabled && e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    tabProducts.SelectedIndex = (tabProducts.SelectedIndex - 1) % tabProducts.TabCount;
                    if (tabProducts.SelectedTab == tabMultiRate)
                    {
                        e.Handled = true;
                        txtSalesMulRate4.Focus();
                    }
                    else if (tabProducts.SelectedTab == tabUnits)
                    {
                        e.Handled = true;
						cmbReportUnit2.Focus();
                    }
                    else if (tabProducts.SelectedTab == tabProductRates)
                    {
                        e.Handled = true;
                        txtMinSalesRate.Focus();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbSalesAddlTax_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!cmbSalesVAT.Enabled && !cmbSalesGST.Enabled && e.Shift == false &&   e.KeyCode == Keys.Return)
                {
                    tabProducts.SelectedIndex =(tabProducts.SelectedIndex + 1) % tabProducts.TabCount;
                    if (tabProducts.SelectedIndex == 0)
                    {
                        e.Handled = true;
                        SaveClick();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbPurVAT_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                //if (!cmbPurAddlTax.Enabled && !cmbPurTax3.Enabled && !cmbPurTax2.Enabled && !cmbPurTax1.Enabled && !cmbPurExciseDuty.Enabled
                //    && !cmbPurDiscount.Enabled && e.Shift == true && e.KeyCode == Keys.Enter)
                //{
                //    tabProducts.SelectedIndex = (tabProducts.SelectedIndex - 1) % tabProducts.TabCount;
                //    if (tabProducts.SelectedTab == tabMultiRate)
                //    {
                //        e.Handled = true;
                //        txtSalesMulRate4.Focus();
                //    }
                //    else if (tabProducts.SelectedTab == tabUnits)
                //    {
                //        e.Handled = true;
                //        cmbReportUnit2.Focus();
                //    }
                //    else if (tabProducts.SelectedTab == tabProductRates)
                //    {
                //        e.Handled = true;
                //        txtMinSalesRate.Focus();
                //    }
                //}
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbSalesVAT_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                //if (!cmbSalesGST.Enabled && e.Shift == false && e.KeyCode == Keys.Return)
                //{
                //    tabProducts.SelectedIndex = (tabProducts.SelectedIndex + 1) % tabProducts.TabCount;
                //    if (tabProducts.SelectedIndex == 0)
                //    {
                //        e.Handled = true;
                //        SaveClick();
                //    }
                //}
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbPurGST_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!cmbPurVAT.Enabled && !cmbPurAddlTax.Enabled && !cmbPurTax3.Enabled && !cmbPurTax2.Enabled && !cmbPurTax1.Enabled
                    && !cmbPurExciseDuty.Enabled && !cmbPurDiscount.Enabled && e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    tabProducts.SelectedIndex = (tabProducts.SelectedIndex - 1) % tabProducts.TabCount;
                    if (tabProducts.SelectedTab == tabMultiRate)
                    {
                        e.Handled = true;
                        txtSalesMulRate4.Focus();
                    }
                    else if (tabProducts.SelectedTab == tabUnits)
                    {
                        e.Handled = true;
                        cmbReportUnit2.Focus();
                    }
                    else if (tabProducts.SelectedTab == tabProductRates)
                    {
                        e.Handled = true;
                        txtMinSalesRate.Focus();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbSalesGST_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    tabProducts.SelectedIndex = (tabProducts.SelectedIndex + 1) % tabProducts.TabCount;
                    if (tabProducts.SelectedIndex == 0)
                    {
                        e.Handled = true;
                        SaveClick();
                    }      
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbUserField1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Shift == true && e.KeyCode == Keys.Return)
            {
                tabProducts.SelectedIndex = (tabProducts.SelectedIndex - 1) % tabProducts.TabCount;
                if (tabProducts.SelectedTab == tabSlabs)
                {
                    e.Handled = true;
                    if (cmbSalesGST.Enabled)
                    {
                        cmbSalesGST.Focus();
                    }
                    else if (cmbSalesVAT.Enabled && !cmbSalesGST.Enabled)
                    {
                        cmbSalesVAT.Focus();
                    }
                    else if (cmbSalesAddlTax.Enabled && !cmbSalesVAT.Enabled && !cmbSalesGST.Enabled)
                    {
                        cmbSalesAddlTax.Focus();
                    }
                    else if (cmbSalesTax3.Enabled && !cmbSalesAddlTax.Enabled && !cmbSalesVAT.Enabled && !cmbSalesGST.Enabled)
                    {
                        cmbSalesTax3.Focus();
                    }
                    else if (cmbSalesTax2.Enabled && !cmbSalesTax3.Enabled && !cmbSalesAddlTax.Enabled && !cmbSalesVAT.Enabled && !cmbSalesGST.Enabled)
                    {
                        cmbSalesTax2.Focus();
                    }
                    else if (cmbSalesTax1.Enabled && !cmbSalesTax2.Enabled && !cmbSalesTax3.Enabled && !cmbSalesAddlTax.Enabled
                        && !cmbSalesVAT.Enabled && !cmbSalesGST.Enabled)
                    {
                        cmbSalesTax1.Focus();
                    }
                    else if (cmbSalesExiceDuty.Enabled && !cmbSalesTax1.Enabled && !cmbSalesTax2.Enabled && !cmbSalesTax3.Enabled && !cmbSalesAddlTax.Enabled
                        && !cmbSalesVAT.Enabled && !cmbSalesGST.Enabled)
                    {
                        cmbSalesExiceDuty.Focus();
                    }
                    else if (cmbSalesDiscount.Enabled && !cmbSalesExiceDuty.Enabled && !cmbSalesTax1.Enabled && !cmbSalesTax2.Enabled && !cmbSalesTax3.Enabled && !cmbSalesAddlTax.Enabled
                       && !cmbSalesVAT.Enabled && !cmbSalesGST.Enabled)
                    {
                        cmbSalesDiscount.Focus();
                    }
                }
                else if (tabProducts.SelectedTab == tabMultiRate)
                {
                    e.Handled = true;
                    txtSalesMulRate4.Focus();
                }
                else if (tabProducts.SelectedTab == tabUnits)
                {
                    e.Handled = true;
                    cmbReportUnit2.Focus();
                }
                else if (tabProducts.SelectedTab == tabProductRates)
                {
                    e.Handled = true;
                    txtMinSalesRate.Focus();
                }
            }
        }
        private void cmbUserField_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                int iNo = (sender as ComboBox).Tag.ToInt32();                
                if (e.Shift == false && e.KeyCode == Keys.Return && iNo == m_UserFieldCount)
                {
                    tabProducts.SelectedIndex =
                            (tabProducts.SelectedIndex + 1) % tabProducts.TabCount;
                    if (tabProducts.SelectedIndex == 0)
                    { SaveClick(); }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtOpenStockRate_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    tabProducts.SelectedIndex =
                            (tabProducts.SelectedIndex + 1) % tabProducts.TabCount;
                    if (tabProducts.SelectedIndex == 0)
                    { SaveClick(); }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void tabProducts_KeyDown(object sender, KeyEventArgs e)
        {
            if (tabProducts.SelectedTab == tabStockLevel && dgStockLevel.CurrentCell == dgStockLevel.Rows[dgStockLevel.Rows.Count - 1].Cells[3] && e.Shift == false && e.KeyCode == Keys.Return)
            {
                e.Handled = true;
                SaveClick();
            }
        }
		private void tabProducts_SelectedIndexChanged(object sender, EventArgs e)
		{
            try
            {
                if (tabProducts.SelectedTab == tabProductRates)
                {
                    SelectButtonProductRates();
                }
                else if (tabProducts.SelectedTab == tabUnits)
                {
                    SelectButtonUnits();
                }
                else if (tabProducts.SelectedTab == tabMultiRate)
                {
                    SelectButtonMultiRates();
                }
                else if (tabProducts.SelectedTab == tabSlabs)
                {
                    SelectButtonSlabs();
                }
                else if (tabProducts.SelectedTab == tabUserFields)
                {
                    SelectButtonUserFields();
                }
                else if (tabProducts.SelectedTab == tabOpeningStock)
                {
                    SelectButtonOpeningStock();
                }
                else if (tabProducts.SelectedTab == tabStockLevel)
                {
                    SelectButtonDepotStockLevel();
                }
                else if(tabProducts.SelectedTab == tabSupplier)
                {
                    SelectButtonSupplier();
                }
                else if (tabProducts.SelectedTab == tabPassport)
                {
                    SelectButtonPassport();
                }
                else if (tabProducts.SelectedTab == tabWork)
                {
                    SelectButtonWork();
                }
                else if (tabProducts.SelectedTab == tabImage)
                {
                    SelectButtonImage();
                }
                else if (tabProducts.SelectedTab == tabSkill)
                {
                    SelectButtonSkills();
                }
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void ProductView_Activated(object sender, EventArgs e)
		{
            try
            {
                txtCode.Focus();
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void txtBaseUnit_Validated(object sender, EventArgs e)
		{
            try
            {
                FillDefaultUnitAndOpenStkUnitCombos();
            }
            catch (Exception)
            {
                throw;
            }
		}
		private void tvMenu_BeforeExpand(object sender, TreeViewCancelEventArgs e)
		{
			if(e.Node.Nodes.Count == 0 || !(e.Node.Nodes[0].Text == ""))   //return if alredy Expanded 
				return;

			try
			{
				tvMenu.Enabled = false;
				e.Node.Nodes.Clear();
				ProductGroup productGp = (ProductGroup)e.Node.Tag;
				if(productGp != null)
				{
					PopulateTreeViewProductGroups(e.Node, productGp.id);
				}
				tvMenu.Enabled = true;
			}
			catch(Exception)
			{
				tvMenu.Enabled = true;
				throw;
			}

		}
		private void btnNewGroup_Click(object sender, EventArgs e)
		{
            atACC.ADM.Masters.ProductGroupView form = new ADM.Masters.ProductGroupView(true);
			form.PrintButton.Visible = false;
			form.SearchButton.Visible = false;
			form.NewButton.Visible = false;
			form.EditButton.Visible = false;
			form.DeleteButton.Visible = false;
			form.SettingsButton.Visible = false;
            if (form.ShowDialog() == DialogResult.OK)
            {
				if(form.CurrentGroup != null)
				{
					PopulateProductGroup();
					int iNewGrpID = form.Tag.ToInt32();
					cmbProductGroup.SelectedValue = cmbProfileGroup.SelectedValue = iNewGrpID;
					ProductGroup newGroup = db.ProductGroups.Where(x => x.id == iNewGrpID).SingleOrDefault();
					if(newGroup != null)
					{
						int iParentGrpIDOfNewGrp = newGroup.FK_Under.ToInt32();
						TreeNode parentNodeOfNewGroup = GetGroupTreeNode(iParentGrpIDOfNewGrp);
						if(parentNodeOfNewGroup != null)
						{
							parentNodeOfNewGroup.Nodes.Clear();
							PopulateTreeViewProductGroups(parentNodeOfNewGroup, iParentGrpIDOfNewGrp);
							GetGroupTreeNode(newGroup.id).Expand();
						}
					}
				}
			}
		}
		
		private void txtCode_Validated(object sender, EventArgs e)
		{
            if (onLoad == true && txtCode.IsTextChanged())
            {
                Product p = db.Products.Where(x => x.Code == txtCode.Text.Trim())
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .SingleOrDefault();
                if (p != null)
                {
                    if (GlobalFunctions.blnLoginUserWiseProductGroup && !GlobalFunctions.blnIsAdmin 
                        && db.LoginUserProductGroupMapps.Any(x => x.FK_UserID == GlobalFunctions.LoginUserID))
                    {
                        var res = (from gr in db.ProductGroups
                                   join mapp in db.LoginUserProductGroupMapps
                                   on gr.id equals mapp.FK_ProductGroupID
                                   join prd in db.Products on gr.id equals prd.FK_ProductGroupID
                                   where prd.id == p.id
                                   && mapp.FK_UserID == GlobalFunctions.LoginUserID
                                   select gr
                                   ).ToList();
                        if (!res.Any())
                        {
                            NewClick();
                            errProvider.SetError(txtCode, MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
                            return;
                        }
                    }
                    ReLoadData(p.id);
                    onPopulate();
                    AfterOnPopulate();
                }
                else
                {
                    isBarcodeAlreadyExist(true);
                }
            }
		}
        private void txtInterBarcode_Validated(object sender, EventArgs e)
        {
            if (onLoad == true && txtInterBarcode.IsTextChanged())
            {
                Product p = db.Products.Where(x => x.InterNationalBarcode == txtInterBarcode.Text.Trim() && txtInterBarcode.Text.Trim() != string.Empty)
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .SingleOrDefault();
                if (p != null && NewRecord)
                {
                    if (atMessageBox.Show(MessageKeys.MsgBarcodeAlreadyExistEnterNewBarcode) == DialogResult.OK)
                    {
                        txtInterBarcode.Focus();
                    }
                }
                else if (p != null && p.id != m_Product.id && !NewRecord)
                {
                    if (atMessageBox.Show(MessageKeys.MsgBarcodeAlreadyExistEnterNewBarcode) == DialogResult.OK)
                    {
                        txtInterBarcode.Focus();
                    }
                }
            }
        }
        private void gdStockLevel_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgStockLevel.CurrentCell.ColumnIndex != 0)
            {
                TextBox tbStockLevel = e.Control as TextBox;
                tbStockLevel.KeyPress += new KeyPressEventHandler(tbStockLevel_KeyPress);
            }

        }
        void tbStockLevel_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
        (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }
        private void btnToArabic_Click(object sender, EventArgs e)
        {
            txtDescription.Text = TransilateArabic(txtProductName.Text);
        }

        private void btnToEnglish_Click(object sender, EventArgs e)
        {
            txtProductName.Text = TransilateEnglish(txtDescription.Text);
        }

        private void tvMenu_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void btnGenBarcode0_Click(object sender, EventArgs e)
        {
            txtInterBarcode.Text = GenerateInterBarcode("0");
        }

        private void btnGenBarcode1_Click(object sender, EventArgs e)
        {
            txtBarcodeUnit1.Text = GenerateInterBarcode("1");
        }

        private void btnGenBarcode2_Click(object sender, EventArgs e)
        {
            txtBarcodeUnit2.Text = GenerateInterBarcode("2");
        }

        private void btnGenBarcode3_Click(object sender, EventArgs e)
        {
            txtBarcodeUnit3.Text = GenerateInterBarcode("3");
        }

        private void btnGenBarcode4_Click(object sender, EventArgs e)
        {
            txtBarcodeUnit4.Text = GenerateInterBarcode("4");
        }
        private void btnHideTree_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.HideTreeView = !Properties.Settings.Default.HideTreeView;
            Properties.Settings.Default.Save();
            HideTreeView(Properties.Settings.Default.HideTreeView);
            if (!Properties.Settings.Default.HideTreeView)
                PopulateTreeView();
        }

        private void btnMoreUnits_Click(object sender, EventArgs e)
        {
            dgUnits.Visible = !dgUnits.Visible;
        }
        #endregion

        #region ShortCuts
        private void ProductView_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.F2)
                {
                    btnNewGroup_Click(null, null);
                }
                if (e.KeyCode == Keys.F9)
                {
                    try
                    {
                        ItemSearchView frm = new ItemSearchView("");
                        if (frm.ShowDialog() == DialogResult.OK)
                        {

                            if (GlobalFunctions.blnLoginUserWiseProductGroup && !GlobalFunctions.blnIsAdmin
                                    && db.LoginUserProductGroupMapps.Any(x => x.FK_UserID == GlobalFunctions.LoginUserID))
                            {
                                var res = (from gr in db.ProductGroups
                                           join mapp in db.LoginUserProductGroupMapps
                                           on gr.id equals mapp.FK_ProductGroupID
                                           join prd in db.Products on gr.id equals prd.FK_ProductGroupID
                                           where prd.id == frm.selectedProductID
                                           && mapp.FK_UserID == GlobalFunctions.LoginUserID
                                           select gr
                                           ).ToList();
                                if (!res.Any())
                                {
                                    NewClick();

                                    errProvider.SetError(txtCode, "You don't have any previlege to edit this product!");
                                    return;
                                }
                            }

                            ReLoadData(frm.selectedProductID);
                            onPopulate();
                            AfterOnPopulate();
                        }
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }
                if(e.Alt && e.Control && e.KeyCode == Keys.U)
                {
                    if(atMessageBox.Show("Are you sure to change unit names, do not change order.",MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        txtBaseUnit.Enabled = txtUnit1.Enabled = txtUnit2.Enabled = txtUnit3.Enabled = txtUnit4.Enabled = true;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private void ProductView_atInitialise()
        {
            try
            {
				LoadSettings();
                fnShowTabPagesBasedOnSettings();
                PopulateWeighScaleMethods();
                PopulateMultiRateName();
				PopulateOpeningStockCombos();
                ShowToolTip();
				PopulateTreeView();
				PopulateProductGroup();
                PopulateProductBrands();
				PopulateTaxCombos();
                PopulateDepot();
                PopulateCountry();

                PrintButton.Visible = GlobalFunctions.blnManpowerSupplyManagement;
                ShareButton.Visible = false;
                
                MaximizeButton.Visible = true;
                MinimizeButton.Visible = true;
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.EnableGST))
                {
                    txtHSNCode.Visible = false;
                    lblHSNCode.Visible = false;
                }
				if(GlobalFunctions.LanguageCulture == "en-US")
				{
					SetSlabsCaption();
				}
                if (GlobalFunctions.blnKeralaFloodCess)
                {
                    lblSalesAdditionalTax.Text = MessageKeys.MsgKFC + " :";
                }
                if (db.Modules.Where(x => x.id == 6).FirstOrDefault().status == false) // Restaurant Management System
                    chkMenuItem.Visible = false;
                
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void ProductView_atAfterInitialise()
        {
            try
            {
				NewClick();
				if(isDialogMode)
				{
					txtProductName.Text = spname;
					if(GlobalFunctions.iLastSelectedGroupIDinProduct != 0)
					{
						cmbProductGroup.SelectedValue = GlobalFunctions.iLastSelectedGroupIDinProduct;
					}
					txtDescription.Focus();
                    chksensescale.Visible =  lblWeighjingScaleMethod.Visible = cmbWeighMethod.Visible = lblPLUNo.Visible = txtPLUNo.Visible = false;
				}
                rbtActive.TabStop = rbtInactive.TabStop = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void ProductView_atNewClick(object source)
        {
            try
            {
                rbtActive.Checked = rbtProfileActive.Checked = true;
                tabProducts.SelectedTab = tabProductRates;
                cmbOpenStockDepo.SelectedValue = iDefaultDepo;
                cmbPurVAT.SelectedValue = iDefaultPurchaseVATSlab;
                cmbSalesVAT.SelectedValue = iDefaultSalesVATSlab;
                
                SelectButtonProductRates();
                GetSeqNo();
                InitEntities();
                DisableSlabsBasedonsettings();
                DisableUnitPurchaseSalesRatesBasedOnSettings();
                PopulateUserFields();
                PopulateProductGroup();
                PopulateProductSubGroups();
                PopulateProductCategories();
                PopulateProductBrands();
                PopulateSkills();
                UpdateTreeView();
                ClearEntities();
                txtCode.Focus();
                SuggestUnitName();
                txtWAC.Enabled = false;
                BindGrid();
                BindUnitGrid();
                if (GlobalFunctions.blnManpowerSupplyManagement)
                {
                    BindProfileWorkDTLGrid();
                    BindProfileSkillDTLs();
                }
                if (GlobalFunctions.blnSupplierProduct)
                {
                    ShowProductSupplier();
                    BindSupplierGrid();
                }
                BindMultiCodeGrid();

                onLoad = true;

            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool ProductView_atValidate(object source)
        {
            try
            {
                errProvider.Clear();
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    errProvider.RightToLeft = true;
                }
                if (txtCode.Text.Trim() == "") 
				{ 
					errProvider.SetError(txtCode, MessageKeys.MsgCodeMustBeEntered);
					tabProducts.SelectedTab = tabProductRates;
					txtCode.Focus();
					return false; 
				}
				if(IsCodeExist())
				{
					errProvider.SetError(txtCode, MessageKeys.MsgCodeAlreadyExist);
					tabProducts.SelectedTab = tabProductRates;
					txtCode.Focus();
					return false;
				}
                if (OPERATORS.Contains(txtCode.Text.Last()))
                {
                    errProvider.SetError(txtCode, MessageKeys.MsgSpecialCharactersAreNotAllowedAtTheEndOfProductCode);
                    tabProducts.SelectedTab = tabProductRates;
                    txtCode.Focus();
                    return false;
                }
                if (txtCode.Text.Trim() != "" && txtCode.Text.Count()>50)
                {
                    errProvider.SetError(txtCode, MessageKeys.MsgProductCodeLengthIsTooLargePleaseReduceTheSame);
                    tabProducts.SelectedTab = tabProductRates;
                    txtCode.Focus();
                    return false;
                }
                if (GlobalFunctions.blnManpowerSupplyManagement)
                    txtProductName.Text = txtFirstName.Text + " " + txtMiddleName.Text + (txtMiddleName.Text.Length > 0 ? " " : "") + txtLastName.Text;
                if (txtProductName.Text.Trim() == "") 
				{ 
					errProvider.SetError(txtProductName, MessageKeys.MsgProductNameMustBeEntered);
					tabProducts.SelectedTab = tabProductRates;
					txtProductName.Focus();
					return false; 
				}
                if (NewRecord && !GlobalFunctions.blnEnableDuplicateProductNameCreation)
                {
                    var _ProductName = db.Products.Where(x => x.Name!= null &&x.Name == txtProductName.Text.Trim()).FirstOrDefault();
                    if (_ProductName != null)
                    {
                        errProvider.SetError(txtProductName, MessageKeys.MsgProductNameAlreadyExists);
                        txtProductName.Focus();
                        return false;
                    }
                }
                if (!NewRecord && !GlobalFunctions.blnEnableDuplicateProductNameCreation)
                {
                    var _ProductName = db.Products.Where(x => x.Name != null && x.Name == txtProductName.Text.Trim() && x.id != m_Product.id).FirstOrDefault();
                    if (_ProductName != null)
                    {
                        errProvider.SetError(txtProductName, MessageKeys.MsgProductNameAlreadyExists);
                        txtProductName.Focus();
                        return false;
                    }
                }
                if (GlobalFunctions.blnManpowerSupplyManagement)
                {
                    if (cmbProfileGroup.Text.Trim() == "")
                    {
                        errProvider.SetError(cmbProductGroup, MessageKeys.MsgProductGroupMustBeSelected.Replace("Product", "Profile"));
                        tabProducts.SelectedTab = tabProductRates;
                        cmbProfileGroup.Focus();
                        return false;
                    }
                }
                else
                {
                    if (cmbProductGroup.Text.Trim() == "")
                    {
                        errProvider.SetError(cmbProductGroup, MessageKeys.MsgProductGroupMustBeSelected);
                        tabProducts.SelectedTab = tabProductRates;
                        cmbProductGroup.Focus();
                        return false;
                    }
                }
                if(chkWeighingScale.Checked && cmbWeighMethod.Text == "")
                {
                    errProvider.SetError(cmbWeighMethod, MessageKeys.MsgMustbeSelected);
                    tabProducts.SelectedTab = tabProductRates;
                    cmbWeighMethod.Focus();
                    return false;
                }
                if (txtPurchaseRate.Value > txtSalesRate.Value && txtSalesRate.Value > 0)
                {
                    //errProvider.SetError(txtSalesRate, MessageKeys.MsgSalesRateShouldNotBeLessThanPurchaseRate);
                    if (atMessageBox.Show("Sales Rate is less than Purchase Rate, Do you want to continue?", MessageBoxButtons.YesNo) == DialogResult.No)
                    {
                        tabProducts.SelectedTab = tabProductRates;
                        txtSalesRate.Focus();
                        return false;
                    }
                }
                if (txtMRP.Value < txtSalesRate.Value && txtSalesRate.Value > 0) 
				{ 
					errProvider.SetError(txtMRP, MessageKeys.MsgMaximumRetailPriceShouldNotBeLessThanSalesRate);
					tabProducts.SelectedTab = tabProductRates;
					txtMRP.Focus();
					return false; 
				}
                if (txtBaseUnit.Text.Trim() != string.Empty && txtUnit1.Text != string.Empty && txtBaseUnit.Text.ToUpper() == txtUnit1.Text.ToUpper()
                    || txtBaseUnit.Text.Trim() != string.Empty && txtUnit2.Text != string.Empty && txtBaseUnit.Text.ToUpper() == txtUnit2.Text.ToUpper()
                    || txtBaseUnit.Text.Trim() != string.Empty && txtUnit3.Text != string.Empty && txtBaseUnit.Text.ToUpper() == txtUnit3.Text.ToUpper()
                    || txtBaseUnit.Text.Trim() != string.Empty && txtUnit4.Text != string.Empty && txtBaseUnit.Text.ToUpper() == txtUnit4.Text.ToUpper()
                    )
                {
                    errProvider.SetError(txtBaseUnit, MessageKeys.MsgNameCanotBeDuplicate);
                    tabProducts.SelectedTab = tabUnits;
                    txtBarcodeUnit1.Focus();
                    return false;
                }
                if (txtUnit1.Text.Trim() != string.Empty && txtBaseUnit.Text != string.Empty && txtUnit1.Text.ToUpper() == txtBaseUnit.Text.ToUpper()
                    || txtUnit1.Text.Trim() != string.Empty && txtUnit2.Text != string.Empty && txtUnit1.Text.ToUpper() == txtUnit2.Text.ToUpper()
                    || txtUnit1.Text.Trim() != string.Empty && txtUnit3.Text != string.Empty && txtUnit1.Text.ToUpper() == txtUnit3.Text.ToUpper()
                    || txtUnit1.Text.Trim() != string.Empty && txtUnit4.Text != string.Empty && txtUnit1.Text.ToUpper() == txtUnit4.Text.ToUpper()
                    )
                {
                    errProvider.SetError(txtUnit1, MessageKeys.MsgNameCanotBeDuplicate);
                    tabProducts.SelectedTab = tabUnits;
                    txtUnit1.Focus();
                    return false;
                }
                if (txtUnit2.Text.Trim() != string.Empty && txtBaseUnit.Text != string.Empty && txtUnit2.Text.ToUpper() == txtBaseUnit.Text.ToUpper()
                    || txtUnit2.Text.Trim() != string.Empty && txtUnit1.Text != string.Empty && txtUnit2.Text.ToUpper() == txtUnit1.Text.ToUpper()
                    || txtUnit2.Text.Trim() != string.Empty && txtUnit3.Text != string.Empty && txtUnit2.Text.ToUpper() == txtUnit3.Text.ToUpper()
                    || txtUnit2.Text.Trim() != string.Empty && txtUnit4.Text != string.Empty && txtUnit2.Text.ToUpper() == txtUnit4.Text.ToUpper()
                    )
                {
                    errProvider.SetError(txtUnit2, MessageKeys.MsgNameCanotBeDuplicate);
                    tabProducts.SelectedTab = tabUnits;
                    txtUnit2.Focus();
                    return false;
                }
                if (txtUnit3.Text.Trim() != string.Empty && txtBaseUnit.Text != string.Empty && txtUnit3.Text.ToUpper() == txtBaseUnit.Text.ToUpper()
                   || txtUnit3.Text.Trim() != string.Empty && txtUnit1.Text != string.Empty && txtUnit3.Text.ToUpper() == txtUnit1.Text.ToUpper()
                   || txtUnit3.Text.Trim() != string.Empty && txtUnit2.Text != string.Empty && txtUnit3.Text.ToUpper() == txtUnit2.Text.ToUpper()
                   || txtUnit3.Text.Trim() != string.Empty && txtUnit4.Text != string.Empty && txtUnit3.Text.ToUpper() == txtUnit4.Text.ToUpper()
                   )
                {
                    errProvider.SetError(txtUnit3, MessageKeys.MsgNameCanotBeDuplicate);
                    tabProducts.SelectedTab = tabUnits;
                    txtUnit3.Focus();
                    return false;
                }
                if (txtUnit4.Text.Trim() != string.Empty && txtBaseUnit.Text != string.Empty && txtUnit4.Text.ToUpper() == txtBaseUnit.Text.ToUpper()
                  || txtUnit4.Text.Trim() != string.Empty && txtUnit1.Text != string.Empty && txtUnit4.Text.ToUpper() == txtUnit1.Text.ToUpper()
                  || txtUnit4.Text.Trim() != string.Empty && txtUnit2.Text != string.Empty && txtUnit4.Text.ToUpper() == txtUnit2.Text.ToUpper()
                  || txtUnit4.Text.Trim() != string.Empty && txtUnit3.Text != string.Empty && txtUnit4.Text.ToUpper() == txtUnit3.Text.ToUpper()
                  )
                {
                    errProvider.SetError(txtUnit4, MessageKeys.MsgNameCanotBeDuplicate);
                    tabProducts.SelectedTab = tabUnits;
                    txtUnit4.Focus();
                    return false;
                }
                if (txtUnit1.Text.Trim() != string.Empty && txtCF1.Text.ToDouble() <= 0) 
				{ 
					errProvider.SetError(txtCF1, MessageKeys.MsgCFValueShouldNotBeEqualToOrLessThanZero);
					tabProducts.SelectedTab = tabUnits;
					txtCF1.Focus();
					return false; 
				}
                if (txtUnit2.Text.Trim() != string.Empty && txtCF2.Text.ToDouble() <= 0) 
				{ 
					errProvider.SetError(txtCF2, MessageKeys.MsgCFValueShouldNotBeEqualToOrLessThanZero);
					tabProducts.SelectedTab = tabUnits;
					txtCF2.Focus();
					return false; 
				}
                if (txtUnit3.Text.Trim() != string.Empty && txtCF3.Text.ToDouble() <= 0) 
				{ 
					errProvider.SetError(txtCF3, MessageKeys.MsgCFValueShouldNotBeEqualToOrLessThanZero);
					tabProducts.SelectedTab = tabUnits;
					txtCF3.Focus();
					return false; 
				}
                if (txtUnit4.Text.Trim() != string.Empty && txtCF4.Text.ToDouble() <= 0) 
				{ 
					errProvider.SetError(txtCF4, MessageKeys.MsgCFValueShouldNotBeEqualToOrLessThanZero);
					tabProducts.SelectedTab = tabUnits;
					txtCF4.Focus();
					return false; 
				}
                if (txtUnit1.Text.Trim() != string.Empty && txtRevCF1.Text.ToDouble() <= 0) 
				{ 
					errProvider.SetError(txtRevCF1, MessageKeys.MsgRevCFValueShouldNotBeEqualToOrLessThanZero);
					tabProducts.SelectedTab = tabUnits;
					txtRevCF1.Focus();
					return false; 
				}
                if (txtUnit2.Text.Trim() != string.Empty && txtRevCF2.Text.ToDouble() <= 0) 
				{ 
					errProvider.SetError(txtRevCF2, MessageKeys.MsgRevCFValueShouldNotBeEqualToOrLessThanZero);
					tabProducts.SelectedTab = tabUnits;
					txtRevCF2.Focus();
					return false; 
				}
                if (txtUnit3.Text.Trim() != string.Empty && txtRevCF3.Text.ToDouble() <= 0) 
				{ 
					errProvider.SetError(txtRevCF3, MessageKeys.MsgRevCFValueShouldNotBeEqualToOrLessThanZero);
					tabProducts.SelectedTab = tabUnits;
					txtRevCF3.Focus();
					return false; 
				}
                if (txtUnit4.Text.Trim() != string.Empty && txtRevCF4.Text.ToDouble() <= 0) 
				{ 
					errProvider.SetError(txtRevCF4, MessageKeys.MsgRevCFValueShouldNotBeEqualToOrLessThanZero);
					tabProducts.SelectedTab = tabUnits;
					txtRevCF4.Focus();
					return false; 
				}
                if (txtBarcodeUnit1.Text.Trim() == txtCode.Text)
                {
                    errProvider.SetError(txtBarcodeUnit1, MessageKeys.MsgBarcodeAndProductCodeMustNotBeTheSame); txtBarcodeUnit1.Focus();
					tabProducts.SelectedTab = tabUnits;
					txtBarcodeUnit1.Focus();
					return false;
                }
                if (txtBarcodeUnit2.Text.Trim() == txtCode.Text)
                {
                    errProvider.SetError(txtBarcodeUnit2, MessageKeys.MsgBarcodeAndProductCodeMustNotBeTheSame); txtBarcodeUnit2.Focus();
					tabProducts.SelectedTab = tabUnits;
					txtBarcodeUnit2.Focus();
					return false;
                }
                if (txtBarcodeUnit3.Text.Trim() == txtCode.Text)
                {
                    errProvider.SetError(txtBarcodeUnit3, MessageKeys.MsgBarcodeAndProductCodeMustNotBeTheSame); txtBarcodeUnit3.Focus();
					tabProducts.SelectedTab = tabUnits;
					txtBarcodeUnit3.Focus();
					return false;
                }
                if (txtBarcodeUnit4.Text.Trim() == txtCode.Text)
                {
                    errProvider.SetError(txtBarcodeUnit4, MessageKeys.MsgBarcodeAndProductCodeMustNotBeTheSame); txtBarcodeUnit4.Focus();
					tabProducts.SelectedTab = tabUnits;
					txtBarcodeUnit4.Focus();
					return false;
                }
				if(txtUnit1.Text.Trim() != string.Empty || txtUnit2.Text.Trim() != string.Empty || txtUnit3.Text.Trim() != string.Empty || txtUnit4.Text.Trim() != string.Empty)
				{
					if(txtBaseUnit.Text.Trim() == string.Empty)
					{						
						errProvider.SetError(txtBaseUnit, MessageKeys.MsgBaseUnitShouldNotBeEmptyWhenAddlUnitIsProvided);
						tabProducts.SelectedTab = tabUnits;
						txtBaseUnit.Focus(); 
						return false;
					}
				}
				if(tabProducts.TabPages.Contains(tabOpeningStock) && txtOpenStockQty.Value >0 && cmbOpenStockDepo.SelectedValue == null) 
                { 
					errProvider.SetError(cmbOpenStockDepo, MessageKeys.MsgDepoMustbeSelected);
					tabProducts.SelectedTab = tabOpeningStock;
					cmbOpenStockDepo.Focus();
					return false; 
				}
                if(GlobalFunctions.blnIntegratePRSCartMobileApp)
                {
                    if(cmbUserField1.Text.Trim()=="")
                    {
                        errProvider.SetError(cmbUserField1, lblUserField1.Text + " " + "Can't be blank!");
                        return false;
                    }
                    if (cmbUserField2.Text.Trim() == "")
                    {
                        errProvider.SetError(cmbUserField2, lblUserField2.Text + " " + "Can't be blank!");
                        return false;
                    }
                    if (cmbUserField3.Text.Trim() == "")
                    {
                        errProvider.SetError(cmbUserField3, lblUserField3.Text + " " + "Can't be blank!");
                        return false;
                    }
                    if (cmbUserField4.Text.Trim() == "")
                    {
                        errProvider.SetError(cmbUserField4, lblUserField4.Text + " " + "Can't be blank!");
                        return false;
                    }
                    if (cmbUserField5.Text.Trim() == "")
                    {
                        errProvider.SetError(cmbUserField5, lblUserField5.Text + " " + "Can't be blank!");
                        return false;
                    }

                }
                foreach (DataGridViewRow drow1 in dgStockLevel.Rows)
                {
                    foreach (DataGridViewRow drow2 in dgStockLevel.Rows)
                    {
                        drow2.ErrorText = "";

                        DepotStockLevel dtl1 = (DepotStockLevel)drow1.DataBoundItem;
                        DepotStockLevel dtl2 = (DepotStockLevel)drow2.DataBoundItem;

                        if (dtl1 != null && dtl2 != null)
                        {
                            if (drow1.Index != drow2.Index && dtl1.FK_DepotID == dtl2.FK_DepotID)
                            {
                                drow2.ErrorText = MessageKeys.MsgDepotSelectedMoreThanOnce;
                                tabProducts.SelectedTab = tabStockLevel;
                                return false;
                            }
                        }
                    }
                }
                if (isBarcodeAlreadyExist())
                {
                    return false;
                }
                if (GlobalFunctions.blnLoginUserWiseProductGroup && !GlobalFunctions.blnIsAdmin
                        && db.LoginUserProductGroupMapps.Any(x => x.FK_UserID == GlobalFunctions.LoginUserID))
                {
                    int iGroupID = cmbProductGroup.SelectedValue.ToString().ToInt32();
                    var res = (from gr in db.ProductGroups
                               join mapp in db.LoginUserProductGroupMapps
                               on gr.id equals mapp.FK_ProductGroupID
                               where gr.id == iGroupID
                               && mapp.FK_UserID == GlobalFunctions.LoginUserID
                               select gr
                               ).ToList();
                    if (!res.Any())
                    {
                        atMessageBox.Show(MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private bool ProductView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                bool NewObject;
                if(GlobalFunctions.blnManpowerSupplyManagement)
                {
                    cmbProductGroup.SelectedValue = cmbProfileGroup.SelectedValue;
                    rbtActive.Checked = rbtProfileActive.Checked;
                    rbtInactive.Checked = rbtProfileInactive.Checked;
                }
                #region ProductTableSection
                // Saving to Product
                NewObject = NewRecord;
                if (m_Product == null)
                {
                    db = atContext.CreateContext();
                    m_Product = new Product();
                    NewObject = true;
                }
                
                m_Product.ContextID = 53;
                m_Product.LoginUserID = GlobalFunctions.LoginUserID;
                m_Product.LocationID = GlobalFunctions.LoginLocationID;
                m_Product.Code = txtCode.Text;
                m_Product.Name = txtProductName.Text;
                m_Product.Description = txtDescription.Text;
                m_Product.Status = rbtActive.Checked ? 1 : 0;
                m_Product.InterNationalBarcode = txtInterBarcode.Text;
                m_Product.Serialized = chkserialized.Checked;
                m_Product.MenuItem = chkMenuItem.Checked;
                m_Product.POSFavourite = chkfavouriteitem.Checked;
                m_Product.FK_ProductSubGroupID = cmbProductSubGroup.SelectedValue.ToInt32() == 0
                    ? null
                    : (int?)cmbProductSubGroup.SelectedValue;
                m_Product.FK_ProductCategoryID = cmbProductCategory.SelectedValue.ToInt32() == 0
                    ? null
                    : (int?)cmbProductCategory.SelectedValue;
                m_Product.FK_ProductBrandID = cmbProductBrand.SelectedValue.ToInt32() == 0
                    ? null
                    : (int?)cmbProductBrand.SelectedValue;
                if (GlobalFunctions.blnIntegratePRSCartMobileApp && cmbfamily.SelectedValue!=null)
                {
                    m_Product.FK_Family = cmbfamily.SelectedValue.ToInt32();
                }
                else
                {
                    m_Product.FK_Family = null;
                }

                if (cmbProductGroup.SelectedValue != null)
                {
                    m_Product.FK_ProductGroupID = cmbProductGroup.SelectedValue.ToString2().ToInt32();
                    GlobalFunctions.iLastSelectedGroupIDinProduct = cmbProductGroup.SelectedValue.ToString2().ToInt32();
					m_GroupNode = GetGroupTreeNode(m_Product.FK_ProductGroupID.ToInt32());
                }
                
               
                if (NewObject)
                {
                    db.Products.AddObject(m_Product);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_Product, EntityState.Modified);
                }
                #endregion

                #region Default rate
                // Saving to ProductRates
                NewObject = NewRecord;
                if (m_DefaultProductRate == null)
                {
                    m_DefaultProductRate = new ProductRates();
                    NewObject = true;
                }
                m_DefaultProductRate.ContextID = 53;
                m_DefaultProductRate.LocationID = GlobalFunctions.LoginLocationID;
                m_DefaultProductRate.LoginUserID = GlobalFunctions.LoginUserID;
                m_DefaultProductRate.PurchaseRate = txtPurchaseRate.Text.ToDecimal();
                m_DefaultProductRate.SalesRate = txtSalesRate.Text.ToDecimal();
                m_DefaultProductRate.MRPRate = txtMRP.Text.ToDecimal();
                m_DefaultProductRate.MinimumSalesRate = txtMinSalesRate.Text.ToDecimal();
                m_DefaultProductRate.isDefault = true;
                m_DefaultProductRate.FK_ProductID = m_Product.id;
                if (NewObject)
                {
                    db.ProductRates.AddObject(m_DefaultProductRate);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_DefaultProductRate, EntityState.Modified);
                }
                #endregion

                #region Saving BaseUnit

                if (txtBaseUnit.Text.Trim() != "")
                {
                    // Saving to ProductUnits
                    NewObject = NewRecord;
                    if (m_ProductBaseUnit == null)
                    {
                        m_ProductBaseUnit = new ProductUnit();
                        NewObject = true;
                    }
                    m_ProductBaseUnit.ContextID = 53;
                    m_ProductBaseUnit.LocationID = GlobalFunctions.LoginLocationID;
                    m_ProductBaseUnit.LoginUserID = GlobalFunctions.LoginUserID;
                    m_ProductBaseUnit.Name = txtBaseUnit.Text.Trim();
                    m_ProductBaseUnit.isBaseUnit = 1;
                    m_ProductBaseUnit.CF = 1;
                    m_ProductBaseUnit.RevCF = 1;
                    m_ProductBaseUnit.FK_ProductID = m_Product.id;
                    if (NewObject)
                    {
                        db.ProductUnits.AddObject(m_ProductBaseUnit);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(m_ProductBaseUnit, EntityState.Modified);
                    }

                    // Saving to ProductRates
                    NewObject = NewRecord;
                    if (m_BaseUnitProductRate == null)
                    {
                        m_BaseUnitProductRate = new ProductRates();
                        NewObject = true;
                    }
                    m_BaseUnitProductRate.ContextID = 53; ;
                    m_BaseUnitProductRate.LocationID = GlobalFunctions.LoginLocationID;
                    m_BaseUnitProductRate.LoginUserID = GlobalFunctions.LoginUserID;
                    m_BaseUnitProductRate.PurchaseRate = txtPurchaseRate.Text.ToDecimal();
                    m_BaseUnitProductRate.SalesRate = txtSalesRate.Text.ToDecimal();
                    m_BaseUnitProductRate.MRPRate = txtMRP.Text.ToDecimal();
                    m_BaseUnitProductRate.MinimumSalesRate = txtMinSalesRate.Text.ToDecimal();
                    m_BaseUnitProductRate.FK_UnitID = m_ProductBaseUnit.id;
                    m_BaseUnitProductRate.isDefault = true;
                    m_BaseUnitProductRate.FK_ProductID = m_Product.id;
                    if (NewObject)
                    {
                        db.ProductRates.AddObject(m_BaseUnitProductRate);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(m_BaseUnitProductRate, EntityState.Modified);
                    }
                }
				else //BaseUnit removed  on edit
				{
					if(m_BaseUnitProductRate != null)
					{
						db.ProductRates.DeleteObject(m_BaseUnitProductRate);
					}
					if(m_ProductBaseUnit != null)
					{
						db.ProductUnits.DeleteObject(m_ProductBaseUnit);
					}					
				}

                #endregion

                #region Saving AddlUnit1
                if (txtUnit1.Text.Trim() != "")
                {
                    // Saving to ProductUnit				
                    NewObject = NewRecord;
                    if (m_AdditionalUnit1 == null)
                    {
                        m_AdditionalUnit1 = new ProductUnit() { id = -1 };
                        NewObject = true;
                    }
                    m_AdditionalUnit1.ContextID = 53;
                    m_AdditionalUnit1.LocationID = GlobalFunctions.LoginLocationID;
                    m_AdditionalUnit1.LoginUserID = GlobalFunctions.LoginUserID;
                    m_AdditionalUnit1.Name = txtUnit1.Text.Trim();
                    m_AdditionalUnit1.CF = txtCF1.Value;
                    m_AdditionalUnit1.RevCF = txtRevCF1.Value;
                    // m_AdditionalUnit1.
                    m_AdditionalUnit1.FK_ProductID = m_Product.id;
                    if (NewObject)
                    {
                        db.ProductUnits.AddObject(m_AdditionalUnit1);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(m_AdditionalUnit1, EntityState.Modified);
                    }

                    // Saving to ProductRates
                    NewObject = NewRecord;
                    if (m_UnitProductRate1 == null)
                    {
                        m_UnitProductRate1 = new ProductRates();
                        NewObject = true;
                    }
                    m_UnitProductRate1.ContextID = 53;
                    m_UnitProductRate1.LocationID = GlobalFunctions.LoginLocationID;
                    m_UnitProductRate1.LoginUserID = GlobalFunctions.LoginUserID;
                    m_UnitProductRate1.PurchaseRate = txtPurRate1.Text.ToDecimal();
                    m_UnitProductRate1.SalesRate = txtSalesRate1.Text.ToDecimal();
                    m_UnitProductRate1.MRPRate = txtMRP.Value * txtCF1.Value;
                    m_UnitProductRate1.isDefault = true;
                    m_UnitProductRate1.FK_UnitID = m_AdditionalUnit1.id;
                    m_UnitProductRate1.UnitBarcode = txtBarcodeUnit1.Text;
                    m_UnitProductRate1.FK_ProductID = m_Product.id;
                    if (NewObject)
                    {
                        db.ProductRates.AddObject(m_UnitProductRate1);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(m_UnitProductRate1, EntityState.Modified);
                    }
                }
				else //AddlUnit1 removed  on edit
				{
					if(m_UnitProductRate1 != null)
					{
						db.ProductRates.DeleteObject(m_UnitProductRate1);
					}
					if(m_AdditionalUnit1 != null)
					{
						db.ProductUnits.DeleteObject(m_AdditionalUnit1);
					}					
				}
                #endregion

                #region Saving AddlUnit2
                if (txtUnit2.Text.Trim() != "")
                {
                    //Saving to ProductUnit
                    NewObject = NewRecord;
                    if (m_AdditionalUnit2 == null)
                    {
                        m_AdditionalUnit2 = new ProductUnit() { id = -2 };
                        NewObject = true;
                    }
                    m_AdditionalUnit2.ContextID = 53;
                    m_AdditionalUnit2.LocationID = GlobalFunctions.LoginLocationID;
                    m_AdditionalUnit2.LoginUserID = GlobalFunctions.LoginUserID;
                    m_AdditionalUnit2.Name = txtUnit2.Text.Trim();
                    m_AdditionalUnit2.CF = txtCF2.Value;
                    m_AdditionalUnit2.RevCF = txtRevCF2.Value;
                    m_AdditionalUnit2.FK_ProductID = m_Product.id; ;
                    if (NewObject)
                    {
                        db.ProductUnits.AddObject(m_AdditionalUnit2);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(m_AdditionalUnit2, EntityState.Modified);
                    }

                    //Saving to ProductRates
                    NewObject = NewRecord;
                    if (m_UnitProductRate2 == null)
                    {
                        m_UnitProductRate2 = new ProductRates();
                        NewObject = true;
                    }
                    m_UnitProductRate2.ContextID = 53;
                    m_UnitProductRate2.LocationID = GlobalFunctions.LoginLocationID;
                    m_UnitProductRate2.LoginUserID = GlobalFunctions.LoginUserID;
                    m_UnitProductRate2.PurchaseRate = txtPurRate2.Text.ToDecimal();
                    m_UnitProductRate2.SalesRate = txtSalesRate2.Text.ToDecimal();
                    m_UnitProductRate2.MRPRate = txtMRP.Value * txtCF2.Value;
                    m_UnitProductRate2.isDefault = true;
                    m_UnitProductRate2.FK_UnitID = m_AdditionalUnit2.id;
                    m_UnitProductRate2.UnitBarcode = txtBarcodeUnit2.Text;
                    m_UnitProductRate2.FK_ProductID = m_Product.id;
                    if (NewObject)
                    {
                        db.ProductRates.AddObject(m_UnitProductRate2);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(m_UnitProductRate2, EntityState.Modified);
                    }
                }
				else //AddlUnit2 removed  on edit
				{
					if(m_UnitProductRate2 != null)
					{
						db.ProductRates.DeleteObject(m_UnitProductRate2);
					}
					if(m_AdditionalUnit2 != null)
					{
						db.ProductUnits.DeleteObject(m_AdditionalUnit2);
					}					
				}
                #endregion

                #region Saving AddlUnit3
                if (txtUnit3.Text.Trim() != "")
                {
                    //Saving to ProductUnit
                    NewObject = NewRecord;
                    if (m_AdditionalUnit3 == null)
                    {
                        m_AdditionalUnit3 = new ProductUnit() { id = -3 };
                        NewObject = true;
                    }
                    m_AdditionalUnit3.ContextID = 53;
                    m_AdditionalUnit3.LocationID = GlobalFunctions.LoginLocationID;
                    m_AdditionalUnit3.LoginUserID = GlobalFunctions.LoginUserID;
                    m_AdditionalUnit3.Name = txtUnit3.Text.Trim();
                    m_AdditionalUnit3.CF = txtCF3.Value;
                    m_AdditionalUnit3.RevCF = txtRevCF3.Value;
                    m_AdditionalUnit3.FK_ProductID = m_Product.id;
                    if (NewObject)
                    {
                        db.ProductUnits.AddObject(m_AdditionalUnit3);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(m_AdditionalUnit3, EntityState.Modified);
                    }

                    //Saving to ProductRates
                    NewObject = NewRecord;
                    if (m_UnitProductRate3 == null)
                    {
                        m_UnitProductRate3 = new ProductRates();
                        NewObject = true;
                    }
                    m_UnitProductRate3.ContextID = 53;
                    m_UnitProductRate3.LocationID = GlobalFunctions.LoginLocationID;
                    m_UnitProductRate3.LoginUserID = GlobalFunctions.LoginUserID;
                    m_UnitProductRate3.PurchaseRate = txtPurRate3.Text.ToDecimal();
                    m_UnitProductRate3.SalesRate = txtSalesRate3.Text.ToDecimal();
                    m_UnitProductRate3.MRPRate = txtMRP.Value * txtCF3.Value;
                    m_UnitProductRate3.isDefault = true;
                    m_UnitProductRate3.FK_UnitID = m_AdditionalUnit3.id;
                    m_UnitProductRate3.UnitBarcode = txtBarcodeUnit3.Text;
                    m_UnitProductRate3.FK_ProductID = m_Product.id;
                    if (NewObject)
                    {
                        db.ProductRates.AddObject(m_UnitProductRate3);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(m_UnitProductRate3, EntityState.Modified);
                    }
                }
				else //AddlUnit3 removed  on edit
				{
					if(m_UnitProductRate3 != null)
					{
						db.ProductRates.DeleteObject(m_UnitProductRate3);
					}
					if(m_AdditionalUnit3 != null)
					{
						db.ProductUnits.DeleteObject(m_AdditionalUnit3);
					}					
				}
                #endregion

                #region Saving AddlUnit4
                if (txtUnit4.Text.Trim() != "")
                {
                    //Saving to ProductUnit
                    NewObject = NewRecord;
                    if (m_AdditionalUnit4 == null)
                    {
                        m_AdditionalUnit4 = new ProductUnit() { id = -4 };
                        NewObject = true;
                    }
                    m_AdditionalUnit4.ContextID = 53;
                    m_AdditionalUnit4.LocationID = GlobalFunctions.LoginLocationID;
                    m_AdditionalUnit4.LoginUserID = GlobalFunctions.LoginUserID;
                    m_AdditionalUnit4.Name = txtUnit4.Text.Trim();
                    m_AdditionalUnit4.CF = txtCF4.Value;
                    m_AdditionalUnit4.RevCF = txtRevCF4.Value;
                    m_AdditionalUnit4.FK_ProductID = m_Product.id;
                    if (NewObject)
                    {
                        db.ProductUnits.AddObject(m_AdditionalUnit4);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(m_AdditionalUnit4, EntityState.Modified);
                    }

                    //Saving to ProductRates
                    NewObject = NewRecord;
                    if (m_UnitProductRate4 == null)
                    {
                        m_UnitProductRate4 = new ProductRates();
                        NewObject = true;
                    }
                    m_UnitProductRate4.ContextID = 53;
                    m_UnitProductRate4.LocationID = GlobalFunctions.LoginLocationID;
                    m_UnitProductRate4.LoginUserID = GlobalFunctions.LoginUserID;
                    m_UnitProductRate4.PurchaseRate = txtPurRate4.Text.ToDecimal();
                    m_UnitProductRate4.SalesRate = txtSalesRate4.Text.ToDecimal();
                    m_UnitProductRate4.MRPRate = txtMRP.Value * txtCF4.Value;
                    m_UnitProductRate4.isDefault = true;
                    m_UnitProductRate4.FK_UnitID = m_AdditionalUnit4.id;
                    m_UnitProductRate4.UnitBarcode = txtBarcodeUnit4.Text;
                    m_UnitProductRate4.FK_ProductID = m_Product.id;
                    if (NewObject)
                    {
                        db.ProductRates.AddObject(m_UnitProductRate4);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(m_UnitProductRate4, EntityState.Modified);
                    }
                }
				else //AddlUni4t removed  on edit
				{
					if(m_UnitProductRate4 != null)
					{
						db.ProductRates.DeleteObject(m_UnitProductRate4);
					}
					if(m_AdditionalUnit4 != null)
					{
						db.ProductUnits.DeleteObject(m_AdditionalUnit4);
					}					
				}
                #endregion

                #region Saving MultiRate
                //**MultiRate1 Section**//
                NewObject = NewRecord;
                if (m_MultiRate1 == null)
                {
                    m_MultiRate1 = new ProductRates();
                    NewObject = true;
                }
                m_MultiRate1.ContextID = 53;
                m_MultiRate1.LocationID = GlobalFunctions.LoginLocationID;
                m_MultiRate1.LoginUserID = GlobalFunctions.LoginUserID;
                m_MultiRate1.PurchaseRate = txtPurMulRate1.Text.ToDecimal();
                m_MultiRate1.SalesRate = txtSalesMulRate1.Text.ToDecimal();
                m_MultiRate1.isDefault = true;
                m_MultiRate1.FK_RateID = 1;
                m_MultiRate1.FK_ProductID = m_Product.id;
                if (NewObject)
                {
                    db.ProductRates.AddObject(m_MultiRate1);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_MultiRate1, EntityState.Modified);
                }

                //**MultiRate2 Section**//
                NewObject = NewRecord;
                if (m_MultiRate2 == null)
                {
                    m_MultiRate2 = new ProductRates();
                    NewObject = true;
                }
                m_MultiRate2.ContextID = 53;
                m_MultiRate2.LocationID = GlobalFunctions.LoginLocationID;
                m_MultiRate2.LoginUserID = GlobalFunctions.LoginUserID;
                m_MultiRate2.PurchaseRate = txtPurMulRate2.Text.ToDecimal();
                m_MultiRate2.SalesRate = txtSalesMulRate2.Text.ToDecimal();
                m_MultiRate2.isDefault = true;
                m_MultiRate2.FK_RateID = 2;
                m_MultiRate2.FK_ProductID = m_Product.id;
                if (NewObject)
                {
                    db.ProductRates.AddObject(m_MultiRate2);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_MultiRate2, EntityState.Modified);
                }

                //**MultiRate3 Section**//
                NewObject = NewRecord;
                if (m_MultiRate3 == null)
                {
                    m_MultiRate3 = new ProductRates();
                    NewObject = true;
                }
                m_MultiRate3.ContextID = 53;
                m_MultiRate3.LocationID = GlobalFunctions.LoginLocationID;
                m_MultiRate3.LoginUserID = GlobalFunctions.LoginUserID;
                m_MultiRate3.PurchaseRate = txtPurMulRate3.Text.ToDecimal();
                m_MultiRate3.SalesRate = txtSalesMulRate3.Text.ToDecimal();
                m_MultiRate3.isDefault = true;
                m_MultiRate3.FK_RateID = 3;
                m_MultiRate3.FK_ProductID = m_Product.id;
                if (NewObject)
                {
                    db.ProductRates.AddObject(m_MultiRate3);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_MultiRate3, EntityState.Modified);
                }

                //**MultiRate4 Section**//
                NewObject = NewRecord;
                if (m_MultiRate4 == null)
                {
                    m_MultiRate4 = new ProductRates();
                    NewObject = true;
                }
                m_MultiRate4.ContextID = 53;
                m_MultiRate4.LocationID = GlobalFunctions.LoginLocationID;
                m_MultiRate4.LoginUserID = GlobalFunctions.LoginUserID;
                m_MultiRate4.PurchaseRate = txtPurMulRate4.Text.ToDecimal();
                m_MultiRate4.SalesRate = txtSalesMulRate4.Text.ToDecimal();
                m_MultiRate4.isDefault = true;
                m_MultiRate4.FK_RateID = 4;
                m_MultiRate4.FK_ProductID = m_Product.id;
                if (NewObject)
                {
                    db.ProductRates.AddObject(m_MultiRate4);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_MultiRate4, EntityState.Modified);
                }

                //**MultiRate5 Section**//
                NewObject = NewRecord;
                if (m_MultiRate5 == null)
                {
                    m_MultiRate5 = new ProductRates();
                    NewObject = true;
                }
                m_MultiRate5.ContextID = 53;
                m_MultiRate5.LocationID = GlobalFunctions.LoginLocationID;
                m_MultiRate5.LoginUserID = GlobalFunctions.LoginUserID;
                m_MultiRate5.PurchaseRate = txtPurMulRate5.Text.ToDecimal();
                m_MultiRate5.SalesRate = txtSalesMulRate5.Text.ToDecimal();
                m_MultiRate5.isDefault = true;
                m_MultiRate5.FK_RateID = 5;
                m_MultiRate5.FK_ProductID = m_Product.id;
                if (NewObject)
                {
                    db.ProductRates.AddObject(m_MultiRate5);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_MultiRate5, EntityState.Modified);
                }
                #endregion

                #region Saving Base Unit MultiRate
                if (txtBaseUnit.Text.Trim() != string.Empty)
                {
                    //**MultiRate1 Section**//
                    NewObject = NewRecord;
                    if (m_BaseUnitMultiRate1 == null)
                    {
                        m_BaseUnitMultiRate1 = new ProductRates();
                        NewObject = true;
                    }
                    m_BaseUnitMultiRate1.ContextID = 53;
                    m_BaseUnitMultiRate1.LocationID = GlobalFunctions.LoginLocationID;
                    m_BaseUnitMultiRate1.LoginUserID = GlobalFunctions.LoginUserID;
                    m_BaseUnitMultiRate1.PurchaseRate = txtPurMulRate1.Text.ToDecimal();
                    m_BaseUnitMultiRate1.SalesRate = txtSalesMulRate1.Text.ToDecimal();
                    m_BaseUnitMultiRate1.isDefault = true;
                    m_BaseUnitMultiRate1.FK_UnitID = m_ProductBaseUnit.id;
                    m_BaseUnitMultiRate1.FK_RateID = 1;
                    m_BaseUnitMultiRate1.FK_ProductID = m_Product.id;
                    if (NewObject)
                    {
                        db.ProductRates.AddObject(m_BaseUnitMultiRate1);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(m_BaseUnitMultiRate1, EntityState.Modified);
                    }

                    //**MultiRate2 Section**//
                    NewObject = NewRecord;
                    if (m_BaseUnitMultiRate2 == null)
                    {
                        m_BaseUnitMultiRate2 = new ProductRates();
                        NewObject = true;
                    }
                    m_BaseUnitMultiRate2.ContextID = 53;
                    m_BaseUnitMultiRate2.LocationID = GlobalFunctions.LoginLocationID;
                    m_BaseUnitMultiRate2.LoginUserID = GlobalFunctions.LoginUserID;
                    m_BaseUnitMultiRate2.PurchaseRate = txtPurMulRate2.Text.ToDecimal();
                    m_BaseUnitMultiRate2.SalesRate = txtSalesMulRate2.Text.ToDecimal();
                    m_BaseUnitMultiRate2.isDefault = true;
                    m_BaseUnitMultiRate2.FK_UnitID = m_ProductBaseUnit.id;
                    m_BaseUnitMultiRate2.FK_RateID = 2;
                    m_BaseUnitMultiRate2.FK_ProductID = m_Product.id;
                    if (NewObject)
                    {
                        db.ProductRates.AddObject(m_BaseUnitMultiRate2);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(m_BaseUnitMultiRate2, EntityState.Modified);
                    }

                    //**MultiRate3 Section**//
                    NewObject = NewRecord;
                    if (m_BaseUnitMultiRate3 == null)
                    {
                        m_BaseUnitMultiRate3 = new ProductRates();
                        NewObject = true;
                    }
                    m_BaseUnitMultiRate3.ContextID = 53;
                    m_BaseUnitMultiRate3.LocationID = GlobalFunctions.LoginLocationID;
                    m_BaseUnitMultiRate3.LoginUserID = GlobalFunctions.LoginUserID;
                    m_BaseUnitMultiRate3.PurchaseRate = txtPurMulRate3.Text.ToDecimal();
                    m_BaseUnitMultiRate3.SalesRate = txtSalesMulRate3.Text.ToDecimal();
                    m_BaseUnitMultiRate3.isDefault = true;
                    m_BaseUnitMultiRate3.FK_UnitID = m_ProductBaseUnit.id;
                    m_BaseUnitMultiRate3.FK_RateID = 3;
                    m_BaseUnitMultiRate3.FK_ProductID = m_Product.id;
                    if (NewObject)
                    {
                        db.ProductRates.AddObject(m_BaseUnitMultiRate3);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(m_BaseUnitMultiRate3, EntityState.Modified);
                    }

                    //**MultiRate4 Section**//
                    NewObject = NewRecord;
                    if (m_BaseUnitMultiRate4 == null)
                    {
                        m_BaseUnitMultiRate4 = new ProductRates();
                        NewObject = true;
                    }
                    m_BaseUnitMultiRate4.ContextID = 53;
                    m_BaseUnitMultiRate4.LocationID = GlobalFunctions.LoginLocationID;
                    m_BaseUnitMultiRate4.LoginUserID = GlobalFunctions.LoginUserID;
                    m_BaseUnitMultiRate4.PurchaseRate = txtPurMulRate4.Text.ToDecimal();
                    m_BaseUnitMultiRate4.SalesRate = txtSalesMulRate4.Text.ToDecimal();
                    m_BaseUnitMultiRate4.isDefault = true;
                    m_BaseUnitMultiRate4.FK_UnitID = m_ProductBaseUnit.id;
                    m_BaseUnitMultiRate4.FK_RateID = 4;
                    m_BaseUnitMultiRate4.FK_ProductID = m_Product.id;
                    if (NewObject)
                    {
                        db.ProductRates.AddObject(m_BaseUnitMultiRate4);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(m_BaseUnitMultiRate4, EntityState.Modified);
                    }

                    //**MultiRate5 Section**//
                    NewObject = NewRecord;
                    if (m_BaseUnitMultiRate5 == null)
                    {
                        m_BaseUnitMultiRate5 = new ProductRates();
                        NewObject = true;
                    }
                    m_BaseUnitMultiRate5.ContextID = 53;
                    m_BaseUnitMultiRate5.LocationID = GlobalFunctions.LoginLocationID;
                    m_BaseUnitMultiRate5.LoginUserID = GlobalFunctions.LoginUserID;
                    m_BaseUnitMultiRate5.PurchaseRate = txtPurMulRate5.Text.ToDecimal();
                    m_BaseUnitMultiRate5.SalesRate = txtSalesMulRate5.Text.ToDecimal();
                    m_BaseUnitMultiRate5.isDefault = true;
                    m_BaseUnitMultiRate5.FK_UnitID = m_ProductBaseUnit.id;
                    m_BaseUnitMultiRate5.FK_RateID = 5;
                    m_BaseUnitMultiRate5.FK_ProductID = m_Product.id;
                    if (NewObject)
                    {
                        db.ProductRates.AddObject(m_BaseUnitMultiRate5);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(m_BaseUnitMultiRate5, EntityState.Modified);
                    }
                }
                else
                {
                    if (m_BaseUnitMultiRate5 != null) { db.DeleteObject(m_BaseUnitMultiRate5); }
                    if (m_BaseUnitMultiRate4 != null) { db.DeleteObject(m_BaseUnitMultiRate4); }
                    if (m_BaseUnitMultiRate3 != null) { db.DeleteObject(m_BaseUnitMultiRate3); }
                    if (m_BaseUnitMultiRate2 != null) { db.DeleteObject(m_BaseUnitMultiRate2); }
                    if (m_BaseUnitMultiRate1 != null) { db.DeleteObject(m_BaseUnitMultiRate1); }
                }
                #endregion

                #region ProductVRLTableSection
                NewObject = NewRecord;
                if (m_ProductVRL == null)
                {
                    m_ProductVRL = new ProductVRL();
                    NewObject = true;
                }
                m_ProductVRL.ContextID = 53;
                m_ProductVRL.LocationID = GlobalFunctions.LoginLocationID;
                m_ProductVRL.LoginUserID = GlobalFunctions.LoginUserID;
                m_ProductVRL.IsNonStock = chkNonStockItem.Checked ? 1 : 0;
                m_ProductVRL.IsRawMaterial = chkRawMaterialItem.Checked;
                m_ProductVRL.IsWeighingScaleProduct = chkWeighingScale.Checked ? 1 : 0;
                m_ProductVRL.MinLimit = txtMinimum.Value;
                m_ProductVRL.ReorderLimit = txtReOrder.Value;
                m_ProductVRL.MaxLimit = txtMaximum.Value;
                m_ProductVRL.HSNCode = txtHSNCode.Text;
                m_ProductVRL.UserField1 = cmbUserField1.Text;
                m_ProductVRL.UserField2 = cmbUserField2.Text;
                m_ProductVRL.UserField3 = cmbUserField3.Text;
                m_ProductVRL.UserField4 = cmbUserField4.Text;
                m_ProductVRL.UserField5 = cmbUserField5.Text;
                m_ProductVRL.UserField6 = cmbUserField6.Text;
                m_ProductVRL.UserField7 = cmbUserField7.Text;
                m_ProductVRL.UserField8 = cmbUserField8.Text;
                m_ProductVRL.UserField9 = cmbUserField9.Text;
                m_ProductVRL.UserField10 = cmbUserField10.Text;
                m_ProductVRL.FK_ProductID = m_Product.id;
                m_ProductVRL.PLUNO = txtPLUNo.Value.ToInt32();
                m_ProductVRL.FK_DefaultPurchaseUnit = cmbPurchaseUnit.SelectedValue == null ? null : (int?)cmbPurchaseUnit.SelectedValue.ToInt32();
                m_ProductVRL.FK_DefaultSalesUnit = cmbSalesUnit.SelectedValue == null ? null : (int?)cmbSalesUnit.SelectedValue.ToInt32();
				m_ProductVRL.FK_ReportUnit1 = cmbReportUnit1.SelectedValue == null ? null : (int?)cmbReportUnit1.SelectedValue.ToInt32();
				m_ProductVRL.FK_ReportUnit2 = cmbReportUnit2.SelectedValue == null ? null : (int?)cmbReportUnit2.SelectedValue.ToInt32();
                m_ProductVRL.FK_OtherUnit1 = cmbOtherUnit1.SelectedValue == null ? null : (int?)cmbOtherUnit1.SelectedValue.ToInt32();
                m_ProductVRL.FK_OtherUnit2 = cmbOtherUnit2.SelectedValue == null ? null : (int?)cmbOtherUnit2.SelectedValue.ToInt32();
                m_ProductVRL.ProductImage = atimageframe.ImageData;
                m_ProductVRL.WeighScaleReadMode = cmbWeighMethod.SelectedValue == null ? null : (int?)cmbWeighMethod.SelectedValue.ToInt32();
                m_ProductVRL.SenseWeighScale = chksensescale.Checked;
                m_ProductVRL.Weight = txtWeight.Value;

                m_ProductVRL.ProductImage1 = atImageFrame1.ImageData;
                m_ProductVRL.Country = cmbCountry.Text;
                m_ProductVRL.CountryCode = cmbCountry.SelectedValue.ToString2();
                m_ProductVRL.PassportNo = txtPassNo.Text;
                m_ProductVRL.PassportIssueDate = dtpPassIssueDate.Value;
                m_ProductVRL.PassportExpiryDate = dtpPassExpiryDate.Value;
                m_ProductVRL.PassportIssuePlace = txtPassPlaceofIssue.Text;
                m_ProductVRL.PassportImage = attachPassport.ImageData;
                m_ProductVRL.VisaNo = txtVisaNo.Text;
                m_ProductVRL.VisaIssueDate = dtpVisaIssueDate.Value;
                m_ProductVRL.VisaExpiryDate = dtpVisaExpiryDate.Value;
                m_ProductVRL.VisaImage = attachVisa.ImageData;
                m_ProductVRL.BirthDate = dtpBirthDate.Value;
                m_ProductVRL.BirthPlace = txtBirthPlace.Text;
                m_ProductVRL.LastName = txtLastName.Text;
                m_ProductVRL.FirstName = txtFirstName.Text;
                m_ProductVRL.MiddleName = txtMiddleName.Text;
                m_ProductVRL.Age = txtAge.Text;
                m_ProductVRL.Religion = cmbReligion.Text;
                m_ProductVRL.BodyHeight = txtBodyHeight.Text;
                m_ProductVRL.BodyWeight = txtBodyWeight.Text;
                m_ProductVRL.MaritalStatus = cmbMaritalStatus.Text;
                m_ProductVRL.NoofChildren = Convert.ToByte(txtNoofChildrens.Value);
                m_ProductVRL.BeneficiaryName = txtBenName.Text;
                m_ProductVRL.BeneficiaryContactNo = txtBenContactNo.Text;
                m_ProductVRL.BeneficiaryRelation = txtBenRelation.Text;
                m_ProductVRL.MotherName = txtMothersName.Text;
                m_ProductVRL.IsHighSchoolGraduate = rbtHighSchoolYes.Checked;                
                m_ProductVRL.IsCollegeGraduate = rbtCollegeYes.Checked;
                m_ProductVRL.IsVocationalCourse = rbtVocationYes.Checked;
                m_ProductVRL.LangMotherTongue = txtLanMotherTongue.Text;
                m_ProductVRL.LangEnglish = GetLangSkill(pnlEngSkill);
                m_ProductVRL.LangArabic = GetLangSkill(pnlAraSkill);
                m_ProductVRL.LangOther = txtLangOther.Text;

                if (NewObject)
                {
                    db.ProductVRLs.AddObject(m_ProductVRL);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_ProductVRL, EntityState.Modified);
                }
                #endregion

                #region ProductSlabTableSection

                    #region Discount Slabs
                    //**Slabs Purchase Discount Section**//
                    if (cmbPurDiscount.SelectedValue.ToString2().ToInt32() != 0 )
                    {
                        NewObject = NewRecord;
                        if (m_SlabPurchaseDiscount == null)
                        {
                            m_SlabPurchaseDiscount = new ProductSlab();
                            
                            NewObject = true;
                        }
                        m_SlabPurchaseDiscount.ContextID = 53;
                        m_SlabPurchaseDiscount.LocationID = GlobalFunctions.LoginLocationID;
                        m_SlabPurchaseDiscount.LoginUserID = GlobalFunctions.LoginUserID;
                        m_SlabPurchaseDiscount.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                        m_SlabPurchaseDiscount.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.Discount;
                        m_SlabPurchaseDiscount.FK_SlabID = cmbPurDiscount.SelectedValue.ToString2().ToInt32();
                        m_SlabPurchaseDiscount.FK_ProductID = m_Product.id;
                        if (NewObject)
                        {
                            db.ProductSlabs.AddObject(m_SlabPurchaseDiscount);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(m_SlabPurchaseDiscount, EntityState.Modified);
                        }
                    }
                    else //Purchase Discount Slab removed on edit
                    {
                        if (m_SlabPurchaseDiscount != null)
                        {
                            db.ProductSlabs.DeleteObject(m_SlabPurchaseDiscount);
                        }
                    }

                    //**Slabs Sales Discount Section**//
                    if (cmbSalesDiscount.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        NewObject = NewRecord;
                        if (m_SlabSalesDiscount == null)
                        {
                            m_SlabSalesDiscount = new ProductSlab();
                            NewObject = true;
                        }
                        m_SlabSalesDiscount.ContextID = 53;
                        m_SlabSalesDiscount.LocationID = GlobalFunctions.LoginLocationID;
                        m_SlabSalesDiscount.LoginUserID = GlobalFunctions.LoginUserID;
                        m_SlabSalesDiscount.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                        m_SlabSalesDiscount.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.Discount;
                        m_SlabSalesDiscount.FK_SlabID = cmbSalesDiscount.SelectedValue.ToString2().ToInt32();
                        m_SlabSalesDiscount.FK_ProductID = m_Product.id;
                        if (NewObject)
                        {
                            db.ProductSlabs.AddObject(m_SlabSalesDiscount);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(m_SlabSalesDiscount, EntityState.Modified);
                        }
                    }
				    else //Sales Discount Slab removed on edit
				    {
					    if(m_SlabSalesDiscount != null)
					    {
						    db.ProductSlabs.DeleteObject(m_SlabSalesDiscount);
					    }
                    }
                    #endregion

                    #region ExciseDuty Slabs
                    //**Slabs Purchase ExciseDuty Section**//
                    if (cmbPurExciseDuty.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        NewObject = NewRecord;
                        if (m_SlabPurchaseExciseDuty == null)
                        {
                            m_SlabPurchaseExciseDuty = new ProductSlab();
                            NewObject = true;
                        }
                        m_SlabPurchaseExciseDuty.ContextID = 53;
                        m_SlabPurchaseExciseDuty.LocationID = GlobalFunctions.LoginLocationID;
                        m_SlabPurchaseExciseDuty.LoginUserID = GlobalFunctions.LoginUserID;
                        m_SlabPurchaseExciseDuty.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                        m_SlabPurchaseExciseDuty.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.ExciseDuty;
                        m_SlabPurchaseExciseDuty.FK_SlabID = cmbPurExciseDuty.SelectedValue.ToString2().ToInt32();
                        m_SlabPurchaseExciseDuty.FK_ProductID = m_Product.id;
                        if (NewObject)
                        {
                            db.ProductSlabs.AddObject(m_SlabPurchaseExciseDuty);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(m_SlabPurchaseExciseDuty, EntityState.Modified);
                        }
                    }
				    else //Purchase Excise Duty Slab removed on edit
				    {
					    if(m_SlabPurchaseExciseDuty != null)
					    {
						    db.ProductSlabs.DeleteObject(m_SlabPurchaseExciseDuty);
					    }
				    }

                    //**Slabs Sales ExciseDuty Section**//
                    if (cmbSalesExiceDuty.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        NewObject = NewRecord;
                        if (m_SlabSalesExciseDuty == null)
                        {
                            m_SlabSalesExciseDuty = new ProductSlab();
                            NewObject = true;
                        }
                        m_SlabSalesExciseDuty.ContextID = 53;
                        m_SlabSalesExciseDuty.LocationID = GlobalFunctions.LoginLocationID;
                        m_SlabSalesExciseDuty.LoginUserID = GlobalFunctions.LoginUserID;
                        m_SlabSalesExciseDuty.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                        m_SlabSalesExciseDuty.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.ExciseDuty;
                        m_SlabSalesExciseDuty.FK_SlabID = cmbSalesExiceDuty.SelectedValue.ToString2().ToInt32();
                        m_SlabSalesExciseDuty.FK_ProductID = m_Product.id;
                        if (NewObject)
                        {
                            db.ProductSlabs.AddObject(m_SlabSalesExciseDuty);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(m_SlabSalesExciseDuty, EntityState.Modified);
                        }
                    }
				    else //Sales Excise Duty Slab removed on edit
				    {
					    if(m_SlabSalesExciseDuty != null)
					    {
						    db.ProductSlabs.DeleteObject(m_SlabSalesExciseDuty);
					    }
                    }
                    #endregion

                    #region Tax1 Slabs
                    //**Slabs Purchase Tax1 Section**//
                    if (cmbPurTax1.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        NewObject = NewRecord;
                        if (m_SlabPurchaseTax1 == null)
                        {
                            m_SlabPurchaseTax1 = new ProductSlab();
                            NewObject = true;
                        }
                        m_SlabPurchaseTax1.ContextID = 53;
                        m_SlabPurchaseTax1.LocationID = GlobalFunctions.LoginLocationID;
                        m_SlabPurchaseTax1.LoginUserID = GlobalFunctions.LoginUserID;
                        m_SlabPurchaseTax1.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                        m_SlabPurchaseTax1.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.TAX1;
                        m_SlabPurchaseTax1.FK_SlabID = cmbPurTax1.SelectedValue.ToString2().ToInt32();
                        m_SlabPurchaseTax1.FK_ProductID = m_Product.id;
                        if (NewObject)
                        {
                            db.ProductSlabs.AddObject(m_SlabPurchaseTax1);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(m_SlabPurchaseTax1, EntityState.Modified);
                        }
                    }
				    else //Purchase Tax1 Slab removed on edit
				    {
					    if(m_SlabPurchaseTax1 != null)
					    {
						    db.ProductSlabs.DeleteObject(m_SlabPurchaseTax1);
					    }
				    }

                    //**Slabs Sales Tax1 Section**//
                    if (cmbSalesTax1.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        NewObject = NewRecord;
                        if (m_SlabSalesTax1 == null)
                        {
                            m_SlabSalesTax1 = new ProductSlab();
                            NewObject = true;
                        }
                        m_SlabSalesTax1.ContextID = 53;
                        m_SlabSalesTax1.LocationID = GlobalFunctions.LoginLocationID;
                        m_SlabSalesTax1.LoginUserID = GlobalFunctions.LoginUserID;
                        m_SlabSalesTax1.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                        m_SlabSalesTax1.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.TAX1;
                        m_SlabSalesTax1.FK_SlabID = cmbSalesTax1.SelectedValue.ToString2().ToInt32();
                        m_SlabSalesTax1.FK_ProductID = m_Product.id;
                        if (NewObject)
                        {
                            db.ProductSlabs.AddObject(m_SlabSalesTax1);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(m_SlabSalesTax1, EntityState.Modified);
                        }
                    }
				    else //Sales Tax1 Slab removed on edit
				    {
					    if(m_SlabSalesTax1 != null)
					    {
						    db.ProductSlabs.DeleteObject(m_SlabSalesTax1);
					    }
                    }
                    #endregion

                    #region Tax2 Slabs
                    //**Slabs Purchase Tax2 Section**//
                    if (cmbPurTax2.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        NewObject = NewRecord;
                        if (m_SlabPurchaseTax2 == null)
                        {
                            m_SlabPurchaseTax2 = new ProductSlab();
                            NewObject = true;
                        }
                        m_SlabPurchaseTax2.ContextID = 53;
                        m_SlabPurchaseTax2.LocationID = GlobalFunctions.LoginLocationID;
                        m_SlabPurchaseTax2.LoginUserID = GlobalFunctions.LoginUserID;
                        m_SlabPurchaseTax2.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                        m_SlabPurchaseTax2.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.TAX2;
                        m_SlabPurchaseTax2.FK_SlabID = cmbPurTax2.SelectedValue.ToString2().ToInt32();
                        m_SlabPurchaseTax2.FK_ProductID = m_Product.id;
                        if (NewObject)
                        {
                            db.ProductSlabs.AddObject(m_SlabPurchaseTax2);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(m_SlabPurchaseTax2, EntityState.Modified);
                        }
                    }
				    else //Purchase Tax2 Slab removed on edit
				    {
					    if(m_SlabPurchaseTax2 != null)
					    {
						    db.ProductSlabs.DeleteObject(m_SlabPurchaseTax2);
					    }
				    }

                    //**Slabs Sales Tax2 Section**//
                    if (cmbSalesTax2.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        NewObject = NewRecord;
                        if (m_SlabSalesTax2 == null)
                        {
                            m_SlabSalesTax2 = new ProductSlab();
                            NewObject = true;
                        }
                        m_SlabSalesTax2.ContextID = 53;
                        m_SlabSalesTax2.LocationID = GlobalFunctions.LoginLocationID;
                        m_SlabSalesTax2.LoginUserID = GlobalFunctions.LoginUserID;
                        m_SlabSalesTax2.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                        m_SlabSalesTax2.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.TAX2;
                        m_SlabSalesTax2.FK_SlabID = cmbSalesTax2.SelectedValue.ToString2().ToInt32();
                        m_SlabSalesTax2.FK_ProductID = m_Product.id;
                        if (NewObject)
                        {
                            db.ProductSlabs.AddObject(m_SlabSalesTax2);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(m_SlabSalesTax2, EntityState.Modified);
                        }
                    }
				    else //Sales Tax2 Slab removed on edit
				    {
					    if(m_SlabSalesTax2 != null)
					    {
						    db.ProductSlabs.DeleteObject(m_SlabSalesTax2);
					    }
                    }
                    #endregion

                    #region Tax3 Slabs
                    //**Slabs Purchase Tax3 Section**//
                    if (cmbPurTax3.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        NewObject = NewRecord;
                        if (m_SlabPurchaseTax3 == null)
                        {
                            m_SlabPurchaseTax3 = new ProductSlab();
                            NewObject = true;
                        }
                        m_SlabPurchaseTax3.ContextID = 53;
                        m_SlabPurchaseTax3.LocationID = GlobalFunctions.LoginLocationID;
                        m_SlabPurchaseTax3.LoginUserID = GlobalFunctions.LoginUserID;
                        m_SlabPurchaseTax3.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                        m_SlabPurchaseTax3.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.TAX3;
                        m_SlabPurchaseTax3.FK_SlabID = cmbPurTax3.SelectedValue.ToString2().ToInt32();
                        m_SlabPurchaseTax3.FK_ProductID = m_Product.id;
                        if (NewObject)
                        {
                            db.ProductSlabs.AddObject(m_SlabPurchaseTax3);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(m_SlabPurchaseTax3, EntityState.Modified);
                        }
                    }
				    else //Purchase Tax3 Slab removed on edit
				    {
					    if(m_SlabPurchaseTax3 != null)
					    {
						    db.ProductSlabs.DeleteObject(m_SlabPurchaseTax3);
					    }
				    }

                    //**Slabs Sales Tax3 Section**//
                    if (cmbSalesTax3.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        NewObject = NewRecord;
                        if (m_SlabSalesTax3 == null)
                        {
                            m_SlabSalesTax3 = new ProductSlab();
                            NewObject = true;
                        }
                        m_SlabSalesTax3.ContextID = 53;
                        m_SlabSalesTax3.LocationID = GlobalFunctions.LoginLocationID;
                        m_SlabSalesTax3.LoginUserID = GlobalFunctions.LoginUserID;
                        m_SlabSalesTax3.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                        m_SlabSalesTax3.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.TAX3;
                        m_SlabSalesTax3.FK_SlabID = cmbSalesTax3.SelectedValue.ToString2().ToInt32();
                        m_SlabSalesTax3.FK_ProductID = m_Product.id;
                        if (NewObject)
                        {
                            db.ProductSlabs.AddObject(m_SlabSalesTax3);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(m_SlabSalesTax3, EntityState.Modified);
                        }
                    }
				    else //Sales Tax3 Slab removed on edit
				    {
					    if(m_SlabSalesTax3 != null)
					    {
						    db.ProductSlabs.DeleteObject(m_SlabSalesTax3);
					    }
                    }
                    #endregion

                    #region AdditionalTax Slabs
                    //**Slabs Purchase AdditionalTax Section**//
                    if (cmbPurAddlTax.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        NewObject = NewRecord;
                        if (m_SlabPurchaseAddlTax == null)
                        {
                            m_SlabPurchaseAddlTax = new ProductSlab();
                            NewObject = true;
                        }
                        m_SlabPurchaseAddlTax.ContextID = 53;
                        m_SlabPurchaseAddlTax.LocationID = GlobalFunctions.LoginLocationID;
                        m_SlabPurchaseAddlTax.LoginUserID = GlobalFunctions.LoginUserID;
                        m_SlabPurchaseAddlTax.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                        m_SlabPurchaseAddlTax.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.AdditionalTax;
                        m_SlabPurchaseAddlTax.FK_SlabID = cmbPurAddlTax.SelectedValue.ToString2().ToInt32();
                        m_SlabPurchaseAddlTax.FK_ProductID = m_Product.id;
                        if (NewObject)
                        {
                            db.ProductSlabs.AddObject(m_SlabPurchaseAddlTax);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(m_SlabPurchaseAddlTax, EntityState.Modified);
                        }
                    }
				    else //Purch addTax Slab removed on edit
				    {
					    if(m_SlabPurchaseAddlTax != null)
					    {
						    db.ProductSlabs.DeleteObject(m_SlabPurchaseAddlTax);
					    }
				    }

                    //**Slabs Sales AdditionalTax Section**//
                    if (cmbSalesAddlTax.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        NewObject = NewRecord;
                        if (m_SlabSalesAddlTax == null)
                        {
                            m_SlabSalesAddlTax = new ProductSlab();
                            NewObject = true;
                        }
                        m_SlabSalesAddlTax.ContextID = 53;
                        m_SlabSalesAddlTax.LocationID = GlobalFunctions.LoginLocationID;
                        m_SlabSalesAddlTax.LoginUserID = GlobalFunctions.LoginUserID;
                        m_SlabSalesAddlTax.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                        m_SlabSalesAddlTax.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.AdditionalTax;
                        m_SlabSalesAddlTax.FK_SlabID = cmbSalesAddlTax.SelectedValue.ToString2().ToInt32();
                        m_SlabSalesAddlTax.FK_ProductID = m_Product.id;
                        if (NewObject)
                        {
                            db.ProductSlabs.AddObject(m_SlabSalesAddlTax);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(m_SlabSalesAddlTax, EntityState.Modified);
                        }
                    }
				    else //Sales addTax Slab removed on edit
				    {
					    if(m_SlabSalesAddlTax != null)
					    {
						    db.ProductSlabs.DeleteObject(m_SlabSalesAddlTax);
					    }
                    }
                    #endregion

                    #region VAT Slabs
                    //**Slabs Purchase VAT Section**//
                    if (cmbPurVAT.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        NewObject = NewRecord;
                        if (m_SlabPurchaseVAT == null)
                        {
                            m_SlabPurchaseVAT = new ProductSlab();
                            NewObject = true;
                        }
                        m_SlabPurchaseVAT.ContextID = 53;
                        m_SlabPurchaseVAT.LocationID = GlobalFunctions.LoginLocationID;
                        m_SlabPurchaseVAT.LoginUserID = GlobalFunctions.LoginUserID;
                        m_SlabPurchaseVAT.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                        m_SlabPurchaseVAT.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.VAT;
                        m_SlabPurchaseVAT.FK_SlabID = cmbPurVAT.SelectedValue.ToString2().ToInt32();
                        m_SlabPurchaseVAT.FK_ProductID = m_Product.id;
                        if (NewObject)
                        {
                            db.ProductSlabs.AddObject(m_SlabPurchaseVAT);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(m_SlabPurchaseVAT, EntityState.Modified);
                        }
                    }
				    else //Purch VAT Slab removed on edit
				    {
					    if(m_SlabPurchaseVAT != null)
					    {
						    db.ProductSlabs.DeleteObject(m_SlabPurchaseVAT);
					    }
				    }

                    //**Slabs Sales VAT Section**//
                    if (cmbSalesVAT.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        NewObject = NewRecord;
                        if (m_SlabSalesVAT == null)
                        {
                            m_SlabSalesVAT = new ProductSlab();
                            NewObject = true;
                        }
                        m_SlabSalesVAT.ContextID = 53;
                        m_SlabSalesVAT.LocationID = GlobalFunctions.LoginLocationID;
                        m_SlabSalesVAT.LoginUserID = GlobalFunctions.LoginUserID;
                        m_SlabSalesVAT.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                        m_SlabSalesVAT.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.VAT;
                        m_SlabSalesVAT.FK_SlabID = cmbSalesVAT.SelectedValue.ToString2().ToInt32();
                        m_SlabSalesVAT.FK_ProductID = m_Product.id;
                        if (NewObject)
                        {
                            db.ProductSlabs.AddObject(m_SlabSalesVAT);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(m_SlabSalesVAT, EntityState.Modified);
                        }
                    }
				    else //Sales VAT Slab removed on edit
				    {
					    if(m_SlabSalesVAT != null)
					    {
						    db.ProductSlabs.DeleteObject(m_SlabSalesVAT);
					    }
                    }
                    #endregion

                    #region GST Slabs
                    //**Slabs Purchase GST Section**//
                    if (cmbPurGST.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        NewObject = NewRecord;
                        if (m_SlabPurchaseGST == null)
                        {
                            m_SlabPurchaseGST = new ProductSlab();
                            NewObject = true;
                        }
                        m_SlabPurchaseGST.ContextID = 53;
                        m_SlabPurchaseGST.LocationID = GlobalFunctions.LoginLocationID;
                        m_SlabPurchaseGST.LoginUserID = GlobalFunctions.LoginUserID;
                        m_SlabPurchaseGST.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                        m_SlabPurchaseGST.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.GST;
                        m_SlabPurchaseGST.FK_SlabID = cmbPurGST.SelectedValue.ToString2().ToInt32();
                        m_SlabPurchaseGST.FK_ProductID = m_Product.id;
                        if (NewObject)
                        {
                            db.ProductSlabs.AddObject(m_SlabPurchaseGST);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(m_SlabPurchaseGST, EntityState.Modified);
                        }
                    }
				    else //Purch GST Slab removed on edit
				    {
					    if(m_SlabPurchaseGST != null)
					    {
						    db.ProductSlabs.DeleteObject(m_SlabPurchaseGST);
					    }
				    }

                    //**Slabs Sales GST Section**//
                    if (cmbSalesGST.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        NewObject = NewRecord;
                        if (m_SlabSalesGST == null)
                        {
                            m_SlabSalesGST = new ProductSlab();
                            NewObject = true;
                        }
                        m_SlabSalesGST.ContextID = 53;
                        m_SlabSalesGST.LocationID = GlobalFunctions.LoginLocationID;
                        m_SlabSalesGST.LoginUserID = GlobalFunctions.LoginUserID;
                        m_SlabSalesGST.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                        m_SlabSalesGST.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.GST;
                        m_SlabSalesGST.FK_SlabID = cmbSalesGST.SelectedValue.ToString2().ToInt32();
                        m_SlabSalesGST.FK_ProductID = m_Product.id;
                        if (NewObject)
                        {
                            db.ProductSlabs.AddObject(m_SlabSalesGST);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(m_SlabSalesGST, EntityState.Modified);
                        }
                    }
				    else //Sales GST Slab removed on edit
				    {
					    if(m_SlabSalesGST != null)
					    {
						    db.ProductSlabs.DeleteObject(m_SlabSalesGST);
					    }
                    }
                    #endregion

                #endregion

                #region Depot Stock Level
                //Update and Save function. First of all old and new records storing into two var as a1 and a2
                var a1 = m_OldDepotStockLevels.Select(x => new { id = x.id });
                var a2 = m_DepotStockLevels.Select(y => new { id = y.id });
                // items having in fisrt var and not having in second var storing in new var as deletedItems for delete. As those items removed from new records.
                var deletedItems = a1.Except(a2);
                // Code for delete removed items
                foreach (var deletedItem in deletedItems)
                {
                    DepotStockLevel delItem = m_OldDepotStockLevels.Where(x => x.id == deletedItem.id).First();
                    db.DepotStockLevels.DeleteObject(delItem);
                    m_DepotStockLevels.Remove(delItem);
                }
                //End delete code
                
                foreach (DepotStockLevel item in m_DepotStockLevels)
                {
                    //if case for removing blank row
                    if (item.FK_DepotID != null)
                    {
                        //Add function. Adding new items in the list
                        if (db.DepotStockLevels.Where(x => x.id == item.id).ToList().Count == 0)
                        {
                            item.FK_ProductID = m_Product.id;
                            db.DepotStockLevels.AddObject(item);
                        } //Update function. Update items already have in the list
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(item, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion

                #region More Units
                //Update and Save function. First of all old and new records storing into two var as a3 and a4
                var a3 = m_OldUnits.Select(x => new { id = x.id });
                var a4 = m_Units.Select(y => new { id = y.id });
                // items having in fisrt var and not having in second var storing in new var as deletedUnitsItems for delete. As those items removed from new records.
                var deletedUnitsItems = a3.Except(a4);
                // Code for delete removed items
                foreach (var deletedItem in deletedUnitsItems)
                {
                    ProductUnit delItem = m_OldUnits.Where(x => x.id == deletedItem.id).First();

                    ProductRates delProductRate = db.ProductRates.Where(x => x.FK_ProductID == m_Product.id && x.isDefault == true && (x.FK_UnitID == delItem.id && x.FK_BatchID == null && x.FK_RateID == null)).SingleOrDefault();
                    db.ProductRates.DeleteObject(delProductRate);
                    db.ProductUnits.DeleteObject(delItem);
                    m_Units.Remove(delItem);
                }
                //End delete code
                int iUnitNo = 5;
                foreach (ProductUnit item in m_Units.OrderBy(x=> x.SlNo))
                {
                    //if case for removing blank row
                    if ((item.Name ?? "") != "")
                    {
                        //Saving to ProductUnit
                        NewObject = NewRecord;
                        ProductUnit productUnitMore = db.ProductUnits.FirstOrDefault(x => x.id == item.id);
                        if (productUnitMore == null)
                        {
                            productUnitMore = new ProductUnit() { id = int.MinValue + iUnitNo++ };
                            NewObject = true;
                        }
                        productUnitMore.ContextID = 53;
                        productUnitMore.LocationID = GlobalFunctions.LoginLocationID;
                        productUnitMore.LoginUserID = GlobalFunctions.LoginUserID;
                        productUnitMore.Name = item.Name;
                        productUnitMore.CF = item.CF;
                        productUnitMore.RevCF = item.RevCF;
                        productUnitMore.FK_ProductID = m_Product.id;
                        if (NewObject)
                        {
                            db.ProductUnits.AddObject(productUnitMore);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(productUnitMore, EntityState.Modified);
                        }

                        //Saving to ProductRates
                        NewObject = NewRecord;
                        ProductRates productRateMore = db.ProductRates.Where(x => x.FK_ProductID == m_Product.id && x.isDefault == true && (x.FK_UnitID == item.id && x.FK_BatchID == null && x.FK_RateID == null)).SingleOrDefault();
                        if (productRateMore == null)
                        {
                            productRateMore = new ProductRates();
                            NewObject = true;
                        }
                        productRateMore.ContextID = 53;
                        productRateMore.LocationID = GlobalFunctions.LoginLocationID;
                        productRateMore.LoginUserID = GlobalFunctions.LoginUserID;
                        productRateMore.PurchaseRate = item.PurchaseRate;
                        productRateMore.SalesRate = item.SalesRate;
                        productRateMore.MRPRate = txtMRP.Value * item.CF;
                        productRateMore.isDefault = true;
                        productRateMore.FK_UnitID = productUnitMore.id;
                        productRateMore.UnitBarcode = item.UnitBarcode;
                        productRateMore.FK_ProductID = m_Product.id;
                        if (NewObject)
                        {
                            db.ProductRates.AddObject(productRateMore);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(productRateMore, EntityState.Modified);
                        }
                    }
                }
                #endregion

                #region Profile Work DTL                
                //Update and Save function. First of all old and new records storing into two var as a5 and a6
                var a5 = m_OldProfileWorkDTLs.Select(x => new { id = x.id });
                var a6 = m_ProfileWorkDTLs.Select(y => new { id = y.id });
                // items having in fisrt var and not having in second var storing in new var as deletedItems for delete. As those items removed from new records.
                var deletedWorkDTLItems = a5.Except(a6);
                // Code for delete removed items
                foreach (var deletedItem in deletedWorkDTLItems)
                {
                    ProfileWorkDTL delItem = m_OldProfileWorkDTLs.Where(x => x.id == deletedItem.id).First();
                    db.ProfileWorkDTLs.DeleteObject(delItem);
                    m_ProfileWorkDTLs.Remove(delItem);
                }
                //End delete code

                foreach (ProfileWorkDTL item in m_ProfileWorkDTLs)
                {
                    //if case for removing blank row
                    if (item.Country != null)
                    {
                        //Add function. Adding new items in the list
                        if (db.ProfileWorkDTLs.Where(x => x.id == item.id).ToList().Count == 0)
                        {
                            item.FK_ProductID = m_Product.id;
                            db.ProfileWorkDTLs.AddObject(item);
                        } //Update function. Update items already have in the list
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(item, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion

                #region Profile Skill DTL   
                SetSkillDTLs();
                //Update and Save function. First of all old and new records storing into two var as a7 and a8
                var a7 = m_OldProfileSkillDTLs.Select(x => new { id = x.id });
                var a8 = m_ProfileSkillDTLs.Select(y => new { id = y.id });
                // items having in fisrt var and not having in second var storing in new var as deletedItems for delete. As those items removed from new records.
                var deletedSkillDTLItems = a7.Except(a8);
                // Code for delete removed items
                foreach (var deletedItem in deletedSkillDTLItems)
                {
                    ProfileSkillDTL delItem = m_OldProfileSkillDTLs.Where(x => x.id == deletedItem.id).First();
                    db.ProfileSkillDTLs.DeleteObject(delItem);
                    m_ProfileSkillDTLs.Remove(delItem);
                }
                //End delete code

                foreach (ProfileSkillDTL item in m_ProfileSkillDTLs)
                {
                    //if case for removing blank row
                    if (item.FK_MVSkillId != null)
                    {
                        //Add function. Adding new items in the list
                        if (db.ProfileSkillDTLs.Where(x => x.id == item.id).ToList().Count == 0)
                        {
                            item.FK_ProductID = m_Product.id;
                            db.ProfileSkillDTLs.AddObject(item);
                        } //Update function. Update items already have in the list
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(item, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion

                #region Multi Code
                //Update and Save function. First of all old and new records storing into two var as a9 and a10
                var a9 = m_OldMultiCodes.Select(x => new { id = x.id });
                var a10 = m_MultiCodes.Select(y => new { id = y.id });
                // items having in fisrt var and not having in second var storing in new var as deletedItems for delete. As those items removed from new records.
                var deletedMultiCodeItems = a9.Except(a10);
                // Code for delete removed items
                foreach (var deletedItem in deletedMultiCodeItems)
                {
                    ProductMultiCode delItem = m_OldMultiCodes.Where(x => x.id == deletedItem.id).First();
                    db.ProductMultiCodes.DeleteObject(delItem);
                    m_MultiCodes.Remove(delItem);
                }
                //End delete code

                int iMultCodeSlNo = 0;
                foreach (ProductMultiCode item in m_MultiCodes)
                {
                    //if case for removing blank row
                    if (item.Code != null)
                    {
                        iMultCodeSlNo++;
                        item.SlNO = iMultCodeSlNo;
                        //Add function. Adding new items in the list
                        if (db.ProductMultiCodes.Where(x => x.id == item.id).ToList().Count == 0)
                        {
                            item.FK_ProductID = m_Product.id;
                            db.ProductMultiCodes.AddObject(item);
                        } //Update function. Update items already have in the list
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(item, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion

                db.SaveChanges();
				#region Opening Stock
				if(tabProducts.TabPages.Contains(tabOpeningStock))
				{
                    db = atContext.CreateContext();
                    m_ProductOpeningStock = db.ProductOpeningStocks.Where(x => x.FK_ProductID == m_Product.id).SingleOrDefault();
					if(txtOpenStockQty.Value > 0)
					{
						NewObject = NewRecord;
						if(m_ProductOpeningStock == null)
						{
							m_ProductOpeningStock = new ProductOpeningStock();
							NewObject = true;
						}
						PostVoucher();
						m_ProductOpeningStock.FK_VoucherHDRID = entVoucherHdr.id;
						m_ProductOpeningStock.ContextID = 53;
						m_ProductOpeningStock.LocationID = GlobalFunctions.LoginLocationID;
						m_ProductOpeningStock.LoginUserID = GlobalFunctions.LoginUserID;
						m_ProductOpeningStock.VoucherDate = dtpOpenStockDate.Value;
						m_ProductOpeningStock.FK_ProductID = m_Product.id;
						m_ProductOpeningStock.FK_DepoBranchID = cmbOpenStockDepo.SelectedValue == null
							? null
							: (int?)cmbOpenStockDepo.SelectedValue.ToInt32();

                        if (cmbOpenStockMultirate.Text.Trim() != string.Empty)
                        {
                            if (cmbOpenStockMultirate.Text == txtPurMulRate1.Text)
                            {
                                m_ProductOpeningStock.FK_RateID = m_MultiRate1.id;
                            }
                            else if (cmbOpenStockMultirate.Text == txtPurMulRate2.Text)
                            {
                                m_ProductOpeningStock.FK_RateID = m_MultiRate2.id;
                            }
                            else if (cmbOpenStockMultirate.Text == txtPurMulRate3.Text)
                            {
                                m_ProductOpeningStock.FK_RateID = m_MultiRate3.id;
                            }
                            else if (cmbOpenStockMultirate.Text == txtPurMulRate4.Text)
                            {
                                m_ProductOpeningStock.FK_RateID = m_MultiRate4.id;
                            }
                            else if (cmbOpenStockMultirate.Text == txtPurMulRate5.Text)
                            {
                                m_ProductOpeningStock.FK_RateID = m_MultiRate5.id;
                            }
                        }
                        else { m_ProductOpeningStock.FK_RateID = null; }

                        //m_ProductOpeningStock.FK_RateID = cmbOpenStockMultirate.SelectedValue == null
                        //    ? null 
                        //    : (int?)cmbOpenStockMultirate.SelectedValue.ToInt32();

                        if (cmbOpenStockUnit.Text.Trim() != string.Empty)
                        {
                            if (cmbOpenStockUnit.Text == txtBaseUnit.Text)
                            {
                                m_ProductOpeningStock.FK_UnitID = m_ProductBaseUnit.id;
                            }
                            else if (cmbOpenStockUnit.Text == txtUnit1.Text)
                            {
                                m_ProductOpeningStock.FK_UnitID = m_AdditionalUnit1.id;
                            }
                            else if (cmbOpenStockUnit.Text == txtUnit2.Text)
                            {
                                m_ProductOpeningStock.FK_UnitID = m_AdditionalUnit2.id;
                            }
                            else if (cmbOpenStockUnit.Text == txtUnit3.Text)
                            {
                                m_ProductOpeningStock.FK_UnitID = m_AdditionalUnit3.id;
                            }
                            else if (cmbOpenStockUnit.Text == txtUnit4.Text)
                            {
                                m_ProductOpeningStock.FK_UnitID = m_AdditionalUnit4.id;
                            }
                        }
                        else { m_ProductOpeningStock.FK_UnitID = null; }

                        //m_ProductOpeningStock.FK_UnitID = cmbOpenStockUnit.SelectedValue == null
                        //    ? null
                        //    : (int?)m_ProductBaseUnit.id;

						m_ProductOpeningStock.UserType1 = txtOpenStockUserType1.Text.Trim() == ""
							? null
							: txtOpenStockUserType1.Text.Trim();
						m_ProductOpeningStock.UserType2 = txtOpenStockUserType2.Text.Trim() == ""
							? null
							: txtOpenStockUserType2.Text.Trim();
						m_ProductOpeningStock.UserType3 = txtOpenStockUserType3.Text.Trim() == ""
							? null
							: txtOpenStockUserType3.Text.Trim();
						m_ProductOpeningStock.UserType4 = txtOpenStockUserType4.Text.Trim() == ""
							? null
							: txtOpenStockUserType4.Text.Trim();
						m_ProductOpeningStock.Qty = txtOpenStockQty.Value;
						m_ProductOpeningStock.Rate = txtOpenStockRate.Value;
						m_ProductOpeningStock.Amount = txtOpenStockQty.Value * txtOpenStockRate.Value;
						m_ProductOpeningStock.GrossAmount = txtOpenStockQty.Value * txtOpenStockRate.Value;
						m_ProductOpeningStock.NetAmount = txtOpenStockQty.Value * txtOpenStockRate.Value;
						if(NewObject)
						{
							db.ProductOpeningStocks.AddObject(m_ProductOpeningStock);
							aniHelper.SaveInventory(ref db, ENMVMTTransactionType.ProductOpeningStock, m_ProductOpeningStock, m_ProductOpeningStock);							
						}
						else
						{
							db.ObjectStateManager.ChangeObjectState(m_ProductOpeningStock, EntityState.Modified);
							aniHelper.UpdateInventory(ref db, ENMVMTTransactionType.ProductOpeningStock, m_ProductOpeningStock, m_ProductOpeningStock);							
						}
						db.SaveChanges();

						if(NewObject)
						{							
							aniHelper.CreateNewBarcode(1, ref db, m_ProductOpeningStock, m_ProductOpeningStock, ENMVMTTransactionType.ProductOpeningStock);
						}
						else
						{
							aniHelper.UpdateBarcode(1, ref db, ENMVMTTransactionType.ProductOpeningStock, iContextID, m_ProductOpeningStock, m_ProductOpeningStock, 1);
						}
						db.SaveChanges();
					}
					else
					{
						m_ProductOpeningStock = db.ProductOpeningStocks.Where(x => x.FK_ProductID == m_Product.id).SingleOrDefault();
						if(m_ProductOpeningStock != null)
						{							
							aniHelper.DeleteInventory(ref db, ENMVMTTransactionType.ProductOpeningStock, m_ProductOpeningStock,
m_ProductOpeningStock);
							int hdrid = m_ProductOpeningStock.id;
							aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.ProductOpeningStock);
							aniHelper.DeleteVoucher(m_ProductOpeningStock.FK_VoucherHDRID, ref db);
							db.DeleteObject(m_ProductOpeningStock);
							db.SaveChanges();
						}
					}
					
				}
                #endregion

                SaveSupplier();

                if (chkWeighingScale.Checked)
                {
                    string sMessage;
                    GlobalFunctions.UpdatePLU(out sMessage);
                }
                if (GlobalFunctions.blnMobileIntegration)
                {
                    GlobalFunctions.AddToFireBase("ITEMS", m_Product.id.ToString());
                }
                if(GlobalFunctions.blnIntegratePRSCartMobileApp)
                {
                    string sNew = (NewRecord ? "TRUE" : "FALSE");
                    GlobalFunctions.AddToPRSCart("ITEMS", m_Product.id.ToString(),sNew);
                }
                aniHelper.UpdateProductRecordStatus(m_Product.id);
				if (isDialogMode)
                {
                    SelectedProductID = m_Product.id;
                    this.FromOtherForm = true;
                    this.DialogResult = DialogResult.OK;
                }
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                iLastProductGroup = m_Product.FK_ProductGroupID ?? 0;
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Save);
                return false;
            }
        }
        private bool ProductView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                if (isDialogMode)
                {
                    this.Close();
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSave);
                return false;
            }
        }
        private void ProductView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.MVTransactionType = (int)ENMVMTTransactionType.Product;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }
        private bool ProductView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    ProductSearch productsearch = new ProductSearch();
                    int iProductId = e.GetSelectedEntity().Cast(productsearch).Id;
                    if (GlobalFunctions.blnLoginUserWiseProductGroup && !GlobalFunctions.blnIsAdmin
                            && db.LoginUserProductGroupMapps.Any(x => x.FK_UserID == GlobalFunctions.LoginUserID))
                    {
                        
                        var res = (from gr in db.ProductGroups
                                   join mapp in db.LoginUserProductGroupMapps
                                   on gr.id equals mapp.FK_ProductGroupID
                                   join prd in db.Products on gr.id equals prd.FK_ProductGroupID
                                   where prd.id == iProductId
                                   && mapp.FK_UserID == GlobalFunctions.LoginUserID
                                   select gr
                                   ).ToList();
                        if (!res.Any())
                        {
                            NewClick();

                            errProvider.SetError(txtCode, "You don't have any previlege to edit this product!");
                            return false;
                        }
                    }
                    onLoad = false;
                    ReLoadData(iProductId);
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSearch);
                return false;
            }
        }
        private bool ProductView_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ProductView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
				DisableSlabsBasedonsettings();
				DisableUnitPurchaseSalesRatesBasedOnSettings();
                BlockProductUnitEditOption(); //If transaction exists
                txtProductName.Focus();
                txtWAC.Enabled = false;
                onLoad = true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
                return;
            }
        }
        private bool ProductView_atDelete(object source, DeleteClickEventArgs e)
        {

            try
            {
				if(m_ProductOpeningStock != null)
				{
					int hdrid = m_ProductOpeningStock.id;
					aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.ProductOpeningStock);
					aniHelper.DeleteInventory(ref db, ENMVMTTransactionType.ProductOpeningStock, m_ProductOpeningStock, m_ProductOpeningStock);
					aniHelper.DeleteVoucher(m_ProductOpeningStock.FK_VoucherHDRID, ref db);
					db.DeleteObject(m_ProductOpeningStock);
				}
                if (m_SlabSalesGST != null) { db.DeleteObject(m_SlabSalesGST); }
                if (m_SlabPurchaseGST != null) { db.DeleteObject(m_SlabPurchaseGST); }
                if (m_SlabSalesVAT != null) { db.DeleteObject(m_SlabSalesVAT); }
                if (m_SlabPurchaseVAT != null) { db.DeleteObject(m_SlabPurchaseVAT); }
                if (m_SlabSalesAddlTax != null) { db.DeleteObject(m_SlabSalesAddlTax); }
                if (m_SlabPurchaseAddlTax != null) { db.DeleteObject(m_SlabPurchaseAddlTax); }
                if (m_SlabSalesTax3 != null) { db.DeleteObject(m_SlabSalesTax3); }
                if (m_SlabPurchaseTax3 != null) { db.DeleteObject(m_SlabPurchaseTax3); }
                if (m_SlabSalesTax2 != null) { db.DeleteObject(m_SlabSalesTax2); }
                if (m_SlabPurchaseTax2 != null) { db.DeleteObject(m_SlabPurchaseTax2); }
                if (m_SlabSalesTax1 != null) { db.DeleteObject(m_SlabSalesTax1); }
                if (m_SlabPurchaseTax1 != null) { db.DeleteObject(m_SlabPurchaseTax1); }
                if (m_SlabSalesDiscount != null) { db.DeleteObject(m_SlabSalesDiscount); }
                if (m_SlabPurchaseDiscount != null) { db.DeleteObject(m_SlabPurchaseDiscount); }
                if (m_ProductVRL != null) { db.DeleteObject(m_ProductVRL); }
                if (m_BaseUnitMultiRate5 != null) { db.DeleteObject(m_BaseUnitMultiRate5); }
                if (m_BaseUnitMultiRate4 != null) { db.DeleteObject(m_BaseUnitMultiRate4); }
                if (m_BaseUnitMultiRate3 != null) { db.DeleteObject(m_BaseUnitMultiRate3); }
                if (m_BaseUnitMultiRate2 != null) { db.DeleteObject(m_BaseUnitMultiRate2); }
                if (m_BaseUnitMultiRate1 != null) { db.DeleteObject(m_BaseUnitMultiRate1); }
                if (m_MultiRate5 != null) { db.DeleteObject(m_MultiRate5); }
                if (m_MultiRate4 != null) { db.DeleteObject(m_MultiRate4); }
                if (m_MultiRate3 != null) { db.DeleteObject(m_MultiRate3); }
                if (m_MultiRate2 != null) { db.DeleteObject(m_MultiRate2); }
                if (m_MultiRate1 != null) { db.DeleteObject(m_MultiRate1); }
                if (m_UnitProductRate1 != null) { db.DeleteObject(m_UnitProductRate1); }
                if (m_UnitProductRate2 != null) { db.DeleteObject(m_UnitProductRate2); }
                if (m_UnitProductRate3 != null) { db.DeleteObject(m_UnitProductRate3); }
                if (m_UnitProductRate4 != null) { db.DeleteObject(m_UnitProductRate4); }
                if (m_AdditionalUnit4 != null) { db.DeleteObject(m_AdditionalUnit4); }
                if (m_AdditionalUnit3 != null) { db.DeleteObject(m_AdditionalUnit3); }
                if (m_AdditionalUnit2 != null) { db.DeleteObject(m_AdditionalUnit2); }
                if (m_AdditionalUnit1 != null) { db.DeleteObject(m_AdditionalUnit1); }
                if (m_ProductBaseUnit != null) { db.DeleteObject(m_ProductBaseUnit); }
                foreach (var deletedItem in m_Units)
                {
                    ProductRates delProductRate = db.ProductRates.Where(x => x.FK_ProductID == m_Product.id && x.isDefault == true && (x.FK_UnitID == deletedItem.id && x.FK_BatchID == null && x.FK_RateID == null)).SingleOrDefault();
                    if(delProductRate != null) db.ProductRates.DeleteObject(delProductRate);
                    db.ProductUnits.DeleteObject(deletedItem);
                }
                db.DeleteObject(m_Product);
                //Delete function - Delete datagridview item from Database using Entity Framework
                foreach (DepotStockLevel item in db.DepotStockLevels.Where(x => x.FK_ProductID == m_Product.id).ToList())
                {
                    db.DepotStockLevels.DeleteObject(item);
                }

                string sql = "delete from TB_ADM_ProductSupplierMapping where FK_ProductID=" + m_Product.id;
                sqlhelper.ExecuteNonQuery(sql);

                db.SaveChanges();
                //End
				UpdateTreeView();
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }

        private void dgUnits_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            ProductUnit pu = (ProductUnit)dgUnits.CurrentRow.DataBoundItem;
            if(pu!=null)
            {
                if (e.ColumnIndex == col_UnitCF.Index || e.ColumnIndex == col_UnitRevCF.Index)
                {
                    if (e.ColumnIndex == col_UnitCF.Index)
                    {
                        pu.RevCF = pu.CF == 0 ? 0 : 1 / pu.CF;
                    }
                    else if (e.ColumnIndex == col_UnitRevCF.Index)
                    {
                        pu.CF = pu.RevCF == 0 ? 0 : 1 / pu.RevCF;
                    }
                    pu.PurchaseRate = txtPurchaseRate.Value * pu.CF;
                    pu.SalesRate = txtSalesRate.Value * pu.CF;
                }
                else if (e.ColumnIndex == col_UnitName.Index)
                    pu.SlNo = dgUnits.CurrentRow.Index + 5;
            }
            
        }

        private bool ProductView_atBarcodePrint(object source)
        {
            ProductBarcodePrintView view = new ProductBarcodePrintView(txtCode.Text, m_NumberFormat, db);
            view.FillBarcodeDetails();
            view.ShowDialog();
            return true;
        }

        private void cmbProductSubGroup_SelectedValueChanged(object sender, EventArgs e)
        {
            PopulateProductCategories();
        }

        private void btnNewSubGroup_Click(object sender, EventArgs e)
        {
            ProductSubGroupView form = new ProductSubGroupView(true, cmbProductGroup.SelectedValue.ToInt32());
            form.PrintButton.Visible = false;
            form.SearchButton.Visible = false;
            form.NewButton.Visible = false;
            form.EditButton.Visible = false;
            form.DeleteButton.Visible = false;
            form.SettingsButton.Visible = false;
            if (form.ShowDialog() == DialogResult.OK)
            {
                if (form.CurrentGroup != null)
                {
                    PopulateProductSubGroups();
                    int iNewGrpID = form.Tag.ToInt32();
                    cmbProductSubGroup.SelectedValue = iNewGrpID;                    
                }
            }
        }

        private void btnNewCategory_Click(object sender, EventArgs e)
        {
            ProductCategoryView form = new ProductCategoryView(true, cmbProductSubGroup.SelectedValue.ToInt32());
            form.PrintButton.Visible = false;
            form.SearchButton.Visible = false;
            form.NewButton.Visible = false;
            form.EditButton.Visible = false;
            form.DeleteButton.Visible = false;
            form.SettingsButton.Visible = false;
            if (form.ShowDialog() == DialogResult.OK)
            {
                if (form.CurrentCategory != null)
                {
                    PopulateProductCategories();
                    int iNewGrpID = form.Tag.ToInt32();
                    cmbProductCategory.SelectedValue = iNewGrpID;
                }
            }
        }

        private void btnNewBrand_Click(object sender, EventArgs e)
        {
            ProductBrandView form = new ProductBrandView(true);
            form.PrintButton.Visible = false;
            form.SearchButton.Visible = false;
            form.NewButton.Visible = false;
            form.EditButton.Visible = false;
            form.DeleteButton.Visible = false;
            form.SettingsButton.Visible = false;
            if (form.ShowDialog() == DialogResult.OK)
            {
                if (form.CurrentBrand != null)
                {
                    PopulateProductBrands();
                    int iNewGrpID = form.Tag.ToInt32();
                    cmbProductBrand.SelectedValue = iNewGrpID;
                }
            }
        }

        private void txtUnit_TextChanged(object sender, EventArgs e)
        {
            UpdateUnitCaptions();
        }

        private void txtCode_Validating(object sender, CancelEventArgs e)
        {
            if (isBarcodeAlreadyExist(true))
            {
                //e.Cancel = true;
            }
        }

        private void txtMothersName_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                txtPurchaseRate.Focus();
            }
        }

        private void txtCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (GlobalFunctions.blnManpowerSupplyManagement && e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                txtLastName.Focus();
            }
        }

        private void btnPassportDetails_Click(object sender, EventArgs e)
        {
            try
            {
                tabProducts.SelectedTab = tabPassport;
                SelectButtonPassport();
                txtPassNo.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void btnWork_Click(object sender, EventArgs e)
        {
            try
            {
                tabProducts.SelectedTab = tabWork;
                SelectButtonWork();
                
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void btnImage_Click(object sender, EventArgs e)
        {
            try
            {
                tabProducts.SelectedTab = tabImage;
                SelectButtonImage();
                
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void btnAddSkills_Click(object sender, EventArgs e)
        {
            MasterValueView view = new MasterValueView((int)ENMasterTypeT4.ProfileSkills);
            view.ShowDialog();
            PopulateSkills();
        }

        private void btnSkill_Click(object sender, EventArgs e)
        {
            try
            {
                tabProducts.SelectedTab = tabSkill;
                SelectButtonSkills();
                
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void rbtHighSchoolYes_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void dgvWorkExp_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is DataGridViewComboBoxEditingControl)
            {
                DataGridViewComboBoxEditingControl cb = (DataGridViewComboBoxEditingControl)e.Control;
                if (cb != null)
                {
                    cb.DropDownStyle = ComboBoxStyle.DropDown;
                    cb.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                   
                    cb.Focus();
                }

            }
        }

        private bool ProductView_atPrint(object source)
        {
            DataSet ds = new DataSet();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("ProductID", m_Product.id));
            
            SqlHelper sqlh = new SqlHelper();
            ds = sqlh.ExecuteProcedure("SP_PrintProduct", sqlParameters);
            ds.Tables[0].TableName = "DTL";
            ds.Tables[1].TableName = "SkillDTL";
            ds.Tables[2].TableName = "WorkDTL";
            PrinterSettings printersetting = new System.Drawing.Printing.PrinterSettings();
            atReportViewer rptV = new atReportViewer();
            rptV.frmReportBase = null;
            
            rptV.Text = "Profile";
            rptV.sCurrentReportCaption = "Profile Print";
            List<atReportParameter> entReportParameters = new List<atReportParameter>();
            rptV.ShowReport(Application.StartupPath + @"\ANI.Masters.Reports\Profile.rdlc", ds, entReportParameters);

            rptV.ShowDialog();
            return true;
        }

        private void cmbUserField5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbUserField4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbUserField3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbUserField2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbUserField1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbUserField6_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbUserField7_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbUserField8_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbUserField9_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbUserField10_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbfamily_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtUnit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TextBox txt = sender as TextBox;
                if (txt.Text == "")
                    cmbReportUnit2_KeyDown(sender, e);
            }
        }

        private void cmbVAT_SelectedValueChanged(object sender, EventArgs e)
        {
            ApplyVATInclChanges();
        }

        public static System.Data.DataTable ExcelToDataTable(string filePath, int sheetIndex)
        {
            FileInfo fileInfo = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(fileInfo))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets[sheetIndex];

                if (worksheet == null)
                    throw new Exception($"Worksheet '{sheetIndex}' not found!");

                int colCount = worksheet.Dimension.Columns;
                int rowCount = worksheet.Dimension.Rows;

                // Get all data as a 2D array (fastest way)
                object[,] data = worksheet.Cells[1, 1, rowCount, colCount].Value as object[,];

                // Create DataTable
                System.Data.DataTable dt = new System.Data.DataTable();

                // Add columns using the first row (assumed to be headers)
                for (int col = 0; col < colCount; col++)
                {
                    dt.Columns.Add(data[0, col]?.ToString() ?? $"Column{col + 1}");
                }

                // Add rows (starting from row index 1 to skip headers)
                for (int row = 1; row < rowCount; row++)
                {
                    DataRow newRow = dt.NewRow();
                    for (int col = 0; col < colCount; col++)
                    {
                        newRow[col] = data[row, col] ?? DBNull.Value;
                    }
                    dt.Rows.Add(newRow);
                }

                return dt;
            }
        }
        private void CalcVATPurchaseAndSalesRate(TextBoxExt sender)
        {
            int purVatSlabID = cmbPurVAT.SelectedValue.ToInt32();
            Slab purVatSlab = entVATSlabs.FirstOrDefault(x => x.id == purVatSlabID);
            int slsVatSlabID = cmbSalesVAT.SelectedValue.ToInt32();
            Slab slsVatSlab = entVATSlabs.FirstOrDefault(x => x.id == slsVatSlabID);

            if (sender.Name == txtPurchaseRate.Name)
            {
                txtVATPurchaseRate.Value = (purVatSlab.isInclusive == 1)
                        ? CalcExclRate(purVatSlab, txtPurchaseRate.Value)
                        : CalcInclRate(purVatSlab, txtPurchaseRate.Value);
            }
            else if (sender.Name == txtVATPurchaseRate.Name)
            {
                txtPurchaseRate.Value = (purVatSlab.isInclusive == 1)
                        ? CalcInclRate(purVatSlab, txtVATPurchaseRate.Value)
                        : CalcExclRate(purVatSlab, txtVATPurchaseRate.Value);
            }
            else if (sender.Name == txtSalesRate.Name)
            {
                txtVATSalesRate.Value = (slsVatSlab.isInclusive == 1)
                    ? CalcExclRate(slsVatSlab, txtSalesRate.Value)
                    : CalcInclRate(slsVatSlab, txtSalesRate.Value);
            }
            else
            {
                txtSalesRate.Value = (slsVatSlab.isInclusive == 1)
                    ? CalcInclRate(slsVatSlab, txtVATSalesRate.Value)
                    : CalcExclRate(slsVatSlab, txtVATSalesRate.Value);
            }
        }
        private void txtPurchaseRate_KeyUp(object sender, KeyEventArgs e)
        {
            CalcVATPurchaseAndSalesRate(sender as TextBoxExt);
        }

        private void txtVATPurchaseRate_KeyUp(object sender, KeyEventArgs e)
        {
            CalcVATPurchaseAndSalesRate(sender as TextBoxExt);
        }

        private void txtVATSalesRate_KeyUp(object sender, KeyEventArgs e)
        {
            CalcVATPurchaseAndSalesRate(sender as TextBoxExt);
        }

        private void btnImportMultiCode_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Excel files (*.xlsx)|*.xlsx";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                int i = 1;
                DataTable dt = ExcelToDataTable(ofd.FileName,1);
                m_MultiCodes = dt.AsEnumerable().Select(x =>
                new ProductMultiCode
                {
                    SlNO = i++,
                    Code = x[0].ToString()
                }).ToList();
                BindMultiCodeGrid();
            }
        }

        private void ProductView_atAfterDelete(object source)
        {
            try
            {				
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterDelete);
                return;
            }
        }
        #endregion
    }
}
