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
using System.Reflection;
namespace atACC.ANI.Masters
{
    public partial class ServiceView : SearchFormBase2
    {
        #region Constructor
        public ServiceView()
        {
            InitializeComponent();
            iContextID =1166;
			_TreeFont = new System.Drawing.Font("Open Sans", 10, FontStyle.Regular);
			_IsFocusOnNewClick = true;
        }
        #endregion

        #region Private Variables
        Service m_Service;
		Service m_OldService;
        List<Service> m_Services;
		List<ServiceGroup> m_ServiceGroups;
        List<ServiceSlab> entServiceSlabs;
        ServiceSlab m_ServiceSlabPurDiscount;
        ServiceSlab m_ServiceSlabSalesDiscount;
        ServiceSlab m_ServiceSlabPurExciseDuty;
        ServiceSlab m_ServiceSlabSalesExciseDuty;
        ServiceSlab m_ServiceSlabPurTax1;
        ServiceSlab m_ServiceSlabSalesTax1;
        ServiceSlab m_ServiceSlabPurTax2;
        ServiceSlab m_ServiceSlabSalesTax2;
        ServiceSlab m_ServiceSlabPurTax3;
        ServiceSlab m_ServiceSlabSalesTax3;
        ServiceSlab m_ServiceSlabPurAddnlTax;
        ServiceSlab m_ServiceSlabSalesAddnlTax;
        ServiceSlab m_ServiceSlabPurVAT;
        ServiceSlab m_ServiceSlabSalesVAT;
        ServiceSlab m_ServiceSlabPurGST;
        ServiceSlab m_ServiceSlabSalesGST;
        atACCContextEntities db;
        CommonLibClasses objLib;
        List<TabPage> tabPages;        
        ToolTip tooltip;
		Font _TreeFont;
		string m_NumberFormat;
		bool _IsFocusOnNewClick;
        bool onLoad = true;
        #endregion

		#region Public Methods
		public override void ReLoadData(int ID)
		{
			try
			{
				Clear();
				db = atContext.CreateContext();
				m_Service = db.Services.Where(x => x.id == ID)
                    .SingleOrDefault();
				m_Service.CopyTo(m_OldService);
				if(m_Service != null)
				{					
					entServiceSlabs = db.ServiceSlabs.Where(x => x.FK_ServiceID == m_Service.id).ToList();
					txtCode.Text = m_Service.ServiceCode;
					txtName.Text = m_Service.ServiceName;
					CmbGroup.SelectedValue = m_Service.FK_ServiceGroupID;
					txtDescription.Text = m_Service.Description;
					txtSACCode.Text = m_Service.SAC;
					rbtActive.Checked = m_Service.Status.toBool();
					rbtInactive.Checked = !m_Service.Status.toBool();
					txtPurchaseRate.Value = m_Service.PurchaseRate.Value;
					txtSalesRate.Value = m_Service.SalesRate.Value;

					//**SlabDiscount**//
					m_ServiceSlabPurDiscount = entServiceSlabs.Where(x => x.FK_ServiceID == m_Service.id && x.FK_MVSlabTypeID == (int)ENMVMTSlabType.Discount && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServicePurchaseInvoice).SingleOrDefault();
					if(m_ServiceSlabPurDiscount != null && m_ServiceSlabPurDiscount.FK_SlabID != null)
					{ CmbPurDiscount.SelectedValue = m_ServiceSlabPurDiscount.FK_SlabID; }

					m_ServiceSlabSalesDiscount = entServiceSlabs.Where(x => x.FK_ServiceID == m_Service.id && x.FK_MVSlabTypeID == (int)ENMVMTSlabType.Discount && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServiceSalesInvoice).SingleOrDefault();
					if(m_ServiceSlabSalesDiscount != null && m_ServiceSlabSalesDiscount.FK_SlabID != null)
					{ CmbSalesDiscount.SelectedValue = m_ServiceSlabSalesDiscount.FK_SlabID; }

					//**SlabExciseDuty**//
					m_ServiceSlabPurExciseDuty = entServiceSlabs.Where(x => x.FK_ServiceID == m_Service.id && x.FK_MVSlabTypeID == (int)ENMVMTSlabType.ExciseDuty && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServicePurchaseInvoice).SingleOrDefault();
					if(m_ServiceSlabPurExciseDuty != null && m_ServiceSlabPurExciseDuty.FK_SlabID != null)
					{ CmbPurExciseDuty.SelectedValue = m_ServiceSlabPurExciseDuty.FK_SlabID; }

					m_ServiceSlabSalesExciseDuty = entServiceSlabs.Where(x => x.FK_ServiceID == m_Service.id && x.FK_MVSlabTypeID == (int)ENMVMTSlabType.ExciseDuty && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServiceSalesInvoice).SingleOrDefault();
					if(m_ServiceSlabSalesExciseDuty != null && m_ServiceSlabSalesExciseDuty.FK_SlabID != null)
					{ CmbSalesExciseDuty.SelectedValue = m_ServiceSlabSalesExciseDuty.FK_SlabID; }

					//**SlabTax1**//
					m_ServiceSlabPurTax1 = entServiceSlabs.Where(x => x.FK_ServiceID == m_Service.id && x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX1 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServicePurchaseInvoice).SingleOrDefault();
					if(m_ServiceSlabPurTax1 != null && m_ServiceSlabPurTax1.FK_SlabID != null)
					{ CmbPurTax1.SelectedValue = m_ServiceSlabPurTax1.FK_SlabID; }

					m_ServiceSlabSalesTax1 = entServiceSlabs.Where(x => x.FK_ServiceID == m_Service.id && x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX1 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServiceSalesInvoice).SingleOrDefault();
					if(m_ServiceSlabSalesTax1 != null && m_ServiceSlabSalesTax1.FK_SlabID != null)
					{ CmbSalesTax1.SelectedValue = m_ServiceSlabSalesTax1.FK_SlabID; }

					//**SlabTax2**//
					m_ServiceSlabPurTax2 = entServiceSlabs.Where(x => x.FK_ServiceID == m_Service.id && x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX2 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServicePurchaseInvoice).SingleOrDefault();
					if(m_ServiceSlabPurTax2 != null && m_ServiceSlabPurTax2.FK_SlabID != null)
					{ CmbPurTax2.SelectedValue = m_ServiceSlabPurTax2.FK_SlabID; }

					m_ServiceSlabSalesTax2 = entServiceSlabs.Where(x => x.FK_ServiceID == m_Service.id && x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX2 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServiceSalesInvoice).SingleOrDefault();
					if(m_ServiceSlabSalesTax2 != null && m_ServiceSlabSalesTax2.FK_SlabID != null)
					{ CmbSalesTax2.SelectedValue = m_ServiceSlabSalesTax2.FK_SlabID; }

					//**SlabTax3**//
					m_ServiceSlabPurTax3 = entServiceSlabs.Where(x => x.FK_ServiceID == m_Service.id && x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX3 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServicePurchaseInvoice).SingleOrDefault();
					if(m_ServiceSlabPurTax3 != null && m_ServiceSlabPurTax3.FK_SlabID != null)
					{ CmbPurTax3.SelectedValue = m_ServiceSlabPurTax3.FK_SlabID; }

					m_ServiceSlabSalesTax3 = entServiceSlabs.Where(x => x.FK_ServiceID == m_Service.id && x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX3 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServiceSalesInvoice).SingleOrDefault();
					if(m_ServiceSlabSalesTax3 != null && m_ServiceSlabSalesTax3.FK_SlabID != null)
					{ CmbSalesTax3.SelectedValue = m_ServiceSlabSalesTax3.FK_SlabID; }

					//**SlabAddnlTax**//
					m_ServiceSlabPurAddnlTax = entServiceSlabs.Where(x => x.FK_ServiceID == m_Service.id && x.FK_MVSlabTypeID == (int)ENMVMTSlabType.AdditionalTax && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServicePurchaseInvoice).SingleOrDefault();
					if(m_ServiceSlabPurAddnlTax != null && m_ServiceSlabPurAddnlTax.FK_SlabID != null)
					{ CmbPurAddnlTax.SelectedValue = m_ServiceSlabPurAddnlTax.FK_SlabID; }

					m_ServiceSlabSalesAddnlTax = entServiceSlabs.Where(x => x.FK_ServiceID == m_Service.id && x.FK_MVSlabTypeID == (int)ENMVMTSlabType.AdditionalTax && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServiceSalesInvoice).SingleOrDefault();
					if(m_ServiceSlabSalesAddnlTax != null && m_ServiceSlabSalesAddnlTax.FK_SlabID != null)
					{ CmbSalesAddnlTax.SelectedValue = m_ServiceSlabSalesAddnlTax.FK_SlabID; }

					//**SlabVAT**//
					m_ServiceSlabPurVAT = entServiceSlabs.Where(x => x.FK_ServiceID == m_Service.id && x.FK_MVSlabTypeID == (int)ENMVMTSlabType.VAT && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServicePurchaseInvoice).SingleOrDefault();
					if(m_ServiceSlabPurVAT != null && m_ServiceSlabPurVAT.FK_SlabID != null)
					{ CmbPurVAT.SelectedValue = m_ServiceSlabPurVAT.FK_SlabID; }

					m_ServiceSlabSalesVAT = entServiceSlabs.Where(x => x.FK_ServiceID == m_Service.id && x.FK_MVSlabTypeID == (int)ENMVMTSlabType.VAT && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServiceSalesInvoice).SingleOrDefault();
					if(m_ServiceSlabSalesVAT != null && m_ServiceSlabSalesVAT.FK_SlabID != null)
					{ CmbSalesVAT.SelectedValue = m_ServiceSlabSalesVAT.FK_SlabID; }

					//**Slabgst**//
					m_ServiceSlabPurGST = entServiceSlabs.Where(x => x.FK_ServiceID == m_Service.id && x.FK_MVSlabTypeID == (int)ENMVMTSlabType.GST && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServicePurchaseInvoice).SingleOrDefault();
					if(m_ServiceSlabPurGST != null && m_ServiceSlabPurGST.FK_SlabID != null)
					{ CmbPurGST.SelectedValue = m_ServiceSlabPurGST.FK_SlabID; }

					m_ServiceSlabSalesGST = entServiceSlabs.Where(x => x.FK_ServiceID == m_Service.id && x.FK_MVSlabTypeID == (int)ENMVMTSlabType.GST && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServiceSalesInvoice).SingleOrDefault();
					if(m_ServiceSlabSalesGST != null && m_ServiceSlabSalesGST.FK_SlabID != null)
					{ CmbSalesGST.SelectedValue = m_ServiceSlabSalesGST.FK_SlabID; }
				}
			}
			catch(Exception)
			{
				throw;
			}
		}
		#endregion

		#region Populate Events
		private void GetSeqNo()
        {
            try
            {
                txtCode.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Service, 0, 0, txtCode.Text);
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
                m_Services = db.Services
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .OrderBy(x=>x.ServiceName)
                    .ToList();
				m_ServiceGroups = db.ServiceGroups
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .OrderBy(x => x.ServiceName)
                    .ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateServiceGroups()
        {
            try
            {
                CmbGroup.DisplayMember = "ServiceName";
                CmbGroup.ValueMember = "id";
                CmbGroup.DataSource = db.ServiceGroups
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .OrderBy(x => x.ServiceName).ToList();
                CmbGroup.SelectedIndex = -1;
            }
            catch (Exception)
            { 
                throw;
            }
        }
        private void EnableSlabsComboBasedonSetting()
        {
            try
            {
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.EnableSlabDiscount))
                {
                    lblPurDiscount.Enabled = false;
                    lblSalesDiscount.Enabled = false;
                    CmbPurDiscount.Enabled = false;
                    CmbSalesDiscount.Enabled = false;
                }
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.EnableExciseDuty))
                {
                    lblPuExciseDuty.Enabled = false;
                    lblSalesExciseDuty.Enabled = false;
                    CmbPurExciseDuty.Enabled = false;
                    CmbSalesExciseDuty.Enabled = false;
                }
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.EnableTAX1))
                {
                    lblPurTax1.Enabled = false;
                    lblSalesTax1.Enabled = false;
                    CmbPurTax1.Enabled = false;
                    CmbSalesTax1.Enabled = false;
                }
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.EnableTAX2))
                {
                    lblPurTax2.Enabled = false;
                    lblSalesTax2.Enabled = false;
                    CmbPurTax2.Enabled = false;
                    CmbSalesTax2.Enabled = false;
                }
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.EnableTAX3))
                {
                    lblPurTax3.Enabled = false;
                    lblSalesTax3.Enabled = false;
                    CmbPurTax3.Enabled = false;
                    CmbSalesTax3.Enabled = false;
                }
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.EnableAddnlTax))
                {
                    lblPurAddnlTax.Enabled = false;
                    lblSalesAddnlTax.Enabled = false;
                    CmbPurAddnlTax.Enabled = false;
                    CmbSalesAddnlTax.Enabled = false;
                }
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.EnableVAT))
                {
                    lblPurVAT.Enabled = false;
                    lblSalesVAT.Enabled = false;
                    CmbPurVAT.Enabled = false;
                    CmbSalesVAT.Enabled = false;
                }
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.EnableGST))
                {
                    lblPurGST.Enabled = false;
                    lblSalesGST.Enabled = false;
                    CmbPurGST.Enabled = false;
                    CmbSalesGST.Enabled = false;
                }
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

                    lblPuExciseDuty.Text = GlobalFunctions.strSlabExciseDutyName;
                    lblSalesExciseDuty.Text = GlobalFunctions.strSlabExciseDutyName;

                    lblPurTax1.Text = GlobalFunctions.strSlabTAX1Name;
                    lblSalesTax1.Text = GlobalFunctions.strSlabTAX1Name;

                    lblPurTax2.Text = GlobalFunctions.strSlabTAX2Name;
                    lblSalesTax2.Text = GlobalFunctions.strSlabTAX2Name;

                    lblPurTax3.Text = GlobalFunctions.strSlabTAX3Name;
                    lblSalesTax3.Text = GlobalFunctions.strSlabTAX3Name;

                    lblPurAddnlTax.Text = GlobalFunctions.strSlabAdditionalTaxName;
                    lblSalesAddnlTax.Text = GlobalFunctions.strSlabAdditionalTaxName;

                    lblPurVAT.Text = GlobalFunctions.strSlabVATName;
                    lblSalesVAT.Text = GlobalFunctions.strSlabVATName;

                    lblPurGST.Text = GlobalFunctions.strSlabGSTName;
                    lblSalesGST.Text = GlobalFunctions.strSlabGSTName;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateDiscountSlabs()
        {
            try
            {
                List<Slab> entDiscountSlabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.Discount).OrderBy(x => x.Name).ToList();
                Slab entDiscountSlab;
                entDiscountSlab = new Slab();
                entDiscountSlab.id = 0;
                entDiscountSlab.Name = MessageKeys.MsgNone;
                entDiscountSlabs.Insert(0, entDiscountSlab);
                objLib.fnFillCombo(ref CmbPurDiscount, entDiscountSlabs, "Name", "id");
                objLib.fnFillCombo(ref CmbSalesDiscount, entDiscountSlabs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateExciseDutySlabs()
        {
            try
            {
                List<Slab> entExciseDutySlabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.ExciseDuty).OrderBy(x => x.Name).ToList();
                Slab entExciseDutySlab;
                entExciseDutySlab = new Slab();
                entExciseDutySlab.id = 0;
                entExciseDutySlab.Name = MessageKeys.MsgNone;
                entExciseDutySlabs.Insert(0, entExciseDutySlab);
                objLib.fnFillCombo(ref CmbPurExciseDuty, entExciseDutySlabs, "Name", "id");
                objLib.fnFillCombo(ref CmbSalesExciseDuty, entExciseDutySlabs, "Name", "id"); 
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateTax1Slabs()
        {
            try
            {
                List<Slab> entTax1Slabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX1).OrderBy(x => x.Name).ToList();
                Slab entTax1Slab;
                entTax1Slab = new Slab();
                entTax1Slab.id = 0;
                entTax1Slab.Name = MessageKeys.MsgNone;
                entTax1Slabs.Insert(0, entTax1Slab);
                objLib.fnFillCombo(ref CmbPurTax1, entTax1Slabs, "Name", "id");
                objLib.fnFillCombo(ref CmbSalesTax1, entTax1Slabs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateTax2Slabs()
        {
            try
            {
                List<Slab> entTax2Slabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX2).OrderBy(x => x.Name).ToList();
                Slab entTax2Slab;
                entTax2Slab = new Slab();
                entTax2Slab.id = 0;
                entTax2Slab.Name = MessageKeys.MsgNone;
                entTax2Slabs.Insert(0, entTax2Slab);
                objLib.fnFillCombo(ref CmbPurTax2, entTax2Slabs, "Name", "id");
                objLib.fnFillCombo(ref CmbSalesTax2, entTax2Slabs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateTax3Slabs()
        {
            try
            {
                List<Slab> entTax3Slabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX3).OrderBy(x => x.Name).ToList();
                Slab entTax3Slab;
                entTax3Slab = new Slab();
                entTax3Slab.id = 0;
                entTax3Slab.Name = MessageKeys.MsgNone;
                entTax3Slabs.Insert(0, entTax3Slab);
                objLib.fnFillCombo(ref CmbPurTax3, entTax3Slabs, "Name", "id");
                objLib.fnFillCombo(ref CmbSalesTax3, entTax3Slabs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateAddnlTaxSlabs()
        {
            try
            {
                List<Slab> entAdditionalTaxSlabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.AdditionalTax).OrderBy(x => x.Name).ToList();
                Slab entAdditionalTaxSlab;
                entAdditionalTaxSlab = new Slab();
                entAdditionalTaxSlab.id = 0;
                entAdditionalTaxSlab.Name = MessageKeys.MsgNone;
                entAdditionalTaxSlabs.Insert(0, entAdditionalTaxSlab);
                objLib.fnFillCombo(ref CmbPurAddnlTax, entAdditionalTaxSlabs, "Name", "id"); 
                objLib.fnFillCombo(ref CmbSalesAddnlTax, entAdditionalTaxSlabs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateVATSlabs()
        {
            try
            {
                List<Slab> entVATSlabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.VAT).OrderBy(x => x.Name).ToList();
                Slab entVATSlab;
                entVATSlab = new Slab();
                entVATSlab.id = 0;
                entVATSlab.Name = MessageKeys.MsgNone;
                entVATSlabs.Insert(0, entVATSlab);
                objLib.fnFillCombo(ref CmbPurVAT, entVATSlabs, "Name", "id");
                objLib.fnFillCombo(ref CmbSalesVAT, entVATSlabs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateGSTSlabs()
        {
            try
            {
                List<Slab> entGSTSlabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.GST).OrderBy(x => x.Name).ToList();
                Slab entGSTSlab;
                entGSTSlab = new Slab();
                entGSTSlab.id = 0;
                entGSTSlab.Name = MessageKeys.MsgNone;
                entGSTSlabs.Insert(0, entGSTSlab);
                objLib.fnFillCombo(ref CmbPurGST, entGSTSlabs, "Name", "id");
                objLib.fnFillCombo(ref CmbSalesGST, entGSTSlabs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonRateDetails()
        {
            try
            {
                tabService.SelectedTab = tabRateDetails;
                btnServiceRate.BackColor = Color.White;
                btnServiceRate.ForeColor = Color.FromArgb(61, 77, 125);
                btnSlabs.BackColor = Color.Transparent;
                btnSlabs.ForeColor = Color.White;
                btnSelected.Top = btnServiceRate.Top;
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
                tabService.SelectedTab = tabSlabs;
                btnSlabs.BackColor = Color.White;
                btnSlabs.ForeColor = Color.FromArgb(61, 77, 125);
                btnServiceRate.BackColor = Color.Transparent;
                btnServiceRate.ForeColor = Color.White;
                btnSelected.Top = btnSlabs.Top;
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
                txtSalesRate.Format = m_NumberFormat;
                txtPurchaseRate.Format = m_NumberFormat;
                txtProfitPerc.Format = m_NumberFormat;
                txtProfitAmount.Format = m_NumberFormat;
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
                btnServiceRate.Visible = false;
                btnSlabs.Visible = false;
                btnSelected.Visible = false; 
                tabPages = new List<TabPage>();
                foreach (TabPage tbs in tabService.TabPages)
                {
                    tabPages.Add(tbs);
                }
                tabService.TabPages.Clear();
                TabPage tbsrate = tabPages.Where(x => x.Name == tabRateDetails.Name).Single();
                TabPage tbslab = tabPages.Where(x => x.Name == tabSlabs.Name).Single();
                tabService.TabPages.Add(tbsrate);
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
                    btnServiceRate.Visible = true;
                    btnSlabs.Visible = true;
                    btnSelected.Visible = true;
                    tabService.TabPages.Add(tbslab);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtCode, MessageKeys.MsgEnterCode);
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterServiceGroupName);
                tooltip.SetToolTip(txtDescription, MessageKeys.MsgEnterDescription);
                tooltip.SetToolTip(CmbGroup, MessageKeys.MsgChooseServiceGroup);
                tooltip.SetToolTip(txtSACCode, MessageKeys.MsgEnterHSNCode);
                tooltip.SetToolTip(rbtActive, MessageKeys.MsgSetStatusAsActive);
                tooltip.SetToolTip(rbtInactive, MessageKeys.MsgSetStatusAsInactive);
                tooltip.SetToolTip(txtPurchaseRate, MessageKeys.MsgEnterPurchaseRate);
                tooltip.SetToolTip(ChkUsingByProfit, MessageKeys.MsgEnableToCalculateSalesRateBasedOnProfitPercAndAmountCorrespondingToPurchaseRate);
                tooltip.SetToolTip(txtProfitPerc, MessageKeys.MsgEnterProfitPercForCalculatingSalesRate);
                tooltip.SetToolTip(txtProfitAmount, MessageKeys.MsgEnterProfitAmountForCalculatingSalesRate);
                tooltip.SetToolTip(txtSalesRate, MessageKeys.MsgEnterSalesRate);
                tooltip.SetToolTip(CmbPurDiscount, MessageKeys.MsgChooseDiscountSlabForPurchase);
                tooltip.SetToolTip(CmbSalesDiscount, MessageKeys.MsgChooseDiscountSlabForSales);
                tooltip.SetToolTip(CmbPurExciseDuty, MessageKeys.MsgChooseExciseDutySlabForPurchase);
                tooltip.SetToolTip(CmbSalesExciseDuty, MessageKeys.MsgChooseExciseDutySlabForSales);
                tooltip.SetToolTip(CmbPurTax1, MessageKeys.MsgChooseTax1SlabForPurchase);
                tooltip.SetToolTip(CmbSalesTax1, MessageKeys.MsgChooseTax1SlabForSales);
                tooltip.SetToolTip(CmbPurTax2, MessageKeys.MsgChooseTax2SlabForPurchase);
                tooltip.SetToolTip(CmbSalesTax2, MessageKeys.MsgChooseTax2SlabForSales);
                tooltip.SetToolTip(CmbPurTax3, MessageKeys.MsgChooseTax3SlabForPurchase);
                tooltip.SetToolTip(CmbSalesTax3, MessageKeys.MsgChooseTax3SlabForSales);
                tooltip.SetToolTip(CmbPurAddnlTax, MessageKeys.MsgChooseAdditionalTaxSlabForPurchase);
                tooltip.SetToolTip(CmbSalesAddnlTax, MessageKeys.MsgChooseAdditionalTaxSlabForSales);
                tooltip.SetToolTip(CmbPurVAT, MessageKeys.MsgChooseVATSlabForPurchase);
                tooltip.SetToolTip(CmbSalesVAT, MessageKeys.MsgChooseVATSlabForSales);
                tooltip.SetToolTip(CmbPurGST, MessageKeys.MsgChooseGSTSlabForPurchase);
                tooltip.SetToolTip(CmbSalesGST, MessageKeys.MsgChooseGSTSlabForSales);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Control Events
        private void ServiceView_Activated(object sender, EventArgs e)
        {
            txtCode.Focus();
        }
        private void txtCode_Validated(object sender, EventArgs e)
        {
            try
            {
                if (onLoad == true && txtCode.IsTextChanged())
                {
                    Service service = db.Services.Where(x => x.ServiceCode == txtCode.Text.Trim())
                        .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                        .SingleOrDefault();
                    if (service != null && txtCode.IsTextChanged())
                    {
                        ReLoadData(service.id);
                        onPopulate();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnServiceRate_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonRateDetails();
                txtPurchaseRate.Focus();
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
                SelectButtonSlabs();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ChkUsingByProfit_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (ChkUsingByProfit.Checked == true)
                {
                    GrpProfitCalc.Enabled = true;
                }
                else
                {
                    GrpProfitCalc.Enabled = false;
                    txtProfitPerc.Text = "";
                    txtProfitAmount.Text = "";
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CalculateSalesRateFromProfitPerc()
        {
            try
            {
                txtSalesRate.Value = (txtPurchaseRate.Value * (1 + txtProfitPerc.Value / 100));
                txtProfitAmount.Value = (txtSalesRate.Value - txtPurchaseRate.Value);
            }
            catch (Exception)
            {  
                throw;
            }
        }
        private void CalculateSaleRatefromProfitAmount()
        {
            try
            {
                txtSalesRate.Value = (txtPurchaseRate.Value + txtProfitAmount.Value);
                txtProfitPerc.Value = ((txtProfitAmount.Value * 100) / txtPurchaseRate.Value);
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
        private void txtProfitPerc_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (ChkUsingByProfit.Checked == true && txtProfitPerc.isValueChanged)
                {
                    CalculateSalesRateFromProfitPerc();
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
                if (ChkUsingByProfit.Checked == true && txtProfitAmount.isValueChanged)
                {
                    CalculateSaleRatefromProfitAmount();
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
                if (ChkUsingByProfit.Checked == true && txtSalesRate.isValueChanged)
                {
                    CalcProfitAmountfromSaleRate();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSalesRate_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    tabService.SelectedIndex = (tabService.SelectedIndex + 1) % tabService.TabCount;
                    if (tabService.SelectedIndex == 0)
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
        private void CmbPurDiscount_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    tabService.SelectedIndex = (tabService.SelectedIndex - 1) % tabService.TabCount;
                    e.Handled = true;
                    txtSalesRate.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CmbSalesDiscount_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!CmbSalesExciseDuty.Enabled && !CmbSalesTax1.Enabled && !CmbSalesTax2.Enabled && !CmbSalesTax3.Enabled
                   && !CmbSalesAddnlTax.Enabled && !CmbSalesVAT.Enabled && !CmbSalesGST.Enabled
                   && e.Shift == false && e.KeyCode == Keys.Return)
                {
                    tabService.SelectedIndex = (tabService.SelectedIndex + 1) % tabService.TabCount;
                    if (tabService.SelectedIndex == 0)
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
        private void CmbPurExciseDuty_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!CmbPurDiscount.Enabled && e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    tabService.SelectedIndex = (tabService.SelectedIndex - 1) % tabService.TabCount;
                    e.Handled = true;
                    txtSalesRate.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CmbSalesExciseDuty_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!CmbSalesTax1.Enabled && !CmbSalesTax2.Enabled && !CmbSalesTax3.Enabled
                   && !CmbSalesAddnlTax.Enabled && !CmbSalesVAT.Enabled && !CmbSalesGST.Enabled
                   && e.Shift == false && e.KeyCode == Keys.Return)
                {
                    tabService.SelectedIndex = (tabService.SelectedIndex + 1) % tabService.TabCount;
                    if (tabService.SelectedIndex == 0)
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
        private void CmbPurTax1_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!CmbPurExciseDuty.Enabled &&!CmbPurDiscount.Enabled && e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    tabService.SelectedIndex = (tabService.SelectedIndex - 1) % tabService.TabCount;
                    e.Handled = true;
                    txtSalesRate.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CmbSalesTax1_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!CmbSalesTax2.Enabled && !CmbSalesTax3.Enabled && !CmbSalesAddnlTax.Enabled && !CmbSalesVAT.Enabled && !CmbSalesGST.Enabled
                   && e.Shift == false && e.KeyCode == Keys.Return)
                {
                    tabService.SelectedIndex = (tabService.SelectedIndex + 1) % tabService.TabCount;
                    if (tabService.SelectedIndex == 0)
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
        private void CmbPurTax2_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!CmbPurTax1.Enabled &&!CmbPurExciseDuty.Enabled && !CmbPurDiscount.Enabled && e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    tabService.SelectedIndex = (tabService.SelectedIndex - 1) % tabService.TabCount;
                    e.Handled = true;
                    txtSalesRate.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CmbSalesTax2_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!CmbSalesTax3.Enabled && !CmbSalesAddnlTax.Enabled && !CmbSalesVAT.Enabled && !CmbSalesGST.Enabled
                   && e.Shift == false && e.KeyCode == Keys.Return)
                {
                    tabService.SelectedIndex = (tabService.SelectedIndex + 1) % tabService.TabCount;
                    if (tabService.SelectedIndex == 0)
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
        private void CmbPurTax3_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if ( !CmbPurTax2.Enabled &&!CmbPurTax1.Enabled && !CmbPurExciseDuty.Enabled && !CmbPurDiscount.Enabled 
                    && e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    tabService.SelectedIndex = (tabService.SelectedIndex - 1) % tabService.TabCount;
                    e.Handled = true;
                    txtSalesRate.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CmbSalesTax3_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!CmbSalesAddnlTax.Enabled && !CmbSalesVAT.Enabled && !CmbSalesGST.Enabled
                   && e.Shift == false && e.KeyCode == Keys.Return)
                {
                    tabService.SelectedIndex = (tabService.SelectedIndex + 1) % tabService.TabCount;
                    if (tabService.SelectedIndex == 0)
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
        private void CmbPurAddnlTax_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!CmbPurTax3.Enabled && !CmbPurTax2.Enabled && !CmbPurTax1.Enabled && !CmbPurExciseDuty.Enabled
                    && !CmbPurDiscount.Enabled && e.Shift == true && e.KeyCode == Keys.Enter)     
                {
                    tabService.SelectedIndex = (tabService.SelectedIndex - 1) % tabService.TabCount;
                    e.Handled = true;
                    txtSalesRate.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CmbSalesAddnlTax_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!CmbSalesVAT.Enabled && !CmbSalesGST.Enabled && e.Shift == false && e.KeyCode == Keys.Return) 
                {
                    tabService.SelectedIndex = (tabService.SelectedIndex + 1) % tabService.TabCount;
                    if (tabService.SelectedIndex == 0)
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
        private void CmbPurVAT_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!CmbPurAddnlTax.Enabled &&!CmbPurTax3.Enabled && !CmbPurTax2.Enabled && !CmbPurTax1.Enabled && !CmbPurExciseDuty.Enabled
                    && !CmbPurDiscount.Enabled && e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    tabService.SelectedIndex = (tabService.SelectedIndex - 1) % tabService.TabCount;
                    e.Handled = true;
                    txtSalesRate.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CmbSalesVAT_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!CmbSalesGST.Enabled && e.Shift == false && e.KeyCode == Keys.Return)
                {
                    tabService.SelectedIndex = (tabService.SelectedIndex + 1) % tabService.TabCount;
                    if (tabService.SelectedIndex == 0)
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
        private void CmbPurGST_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if ( !CmbPurVAT.Enabled && !CmbPurAddnlTax.Enabled && !CmbPurTax3.Enabled && !CmbPurTax2.Enabled
                    && !CmbPurTax1.Enabled && !CmbPurExciseDuty.Enabled && !CmbPurDiscount.Enabled
                     && e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    tabService.SelectedIndex = (tabService.SelectedIndex - 1) % tabService.TabCount;
                    e.Handled = true;
                    txtSalesRate.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CmbSalesGST_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    tabService.SelectedIndex = (tabService.SelectedIndex + 1) % tabService.TabCount;
                    if (tabService.SelectedIndex == 0)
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
		private void btnNewGroup_Click(object sender, EventArgs e)
		{
			Assembly assembly = Assembly.LoadFile(Application.StartupPath + "\\atACC.ANI.Masters.dll");
			Type type = assembly.GetType("atACC.ANI.Masters.ServiceGroupView");
			Object[] args = new Object[] { true };
			SearchFormBase2 form = (SearchFormBase2)Activator.CreateInstance(type, args);

			form.PrintButton.Visible = false;
			form.SearchButton.Visible = false;
			form.NewButton.Visible = false;
			form.EditButton.Visible = false;
			form.DeleteButton.Visible = false;
			form.SettingsButton.Visible = false;
			form.ShowDialog();
			form.StartPosition = FormStartPosition.CenterScreen;
			if(form.DialogResult == System.Windows.Forms.DialogResult.OK)
			{
				if(form.Tag != null)
				{
					InitEntities();
					PopulateServiceGroups();
					int iNewGrpID = form.Tag.ToInt32();
					CmbGroup.SelectedValue = iNewGrpID;
					ServiceGroup newGroup = db.ServiceGroups.Where(x => x.id == iNewGrpID).SingleOrDefault();
					if(newGroup != null)
					{
						UpdateTreeView(newGroup.FK_Under.ToInt32());
					}
				}
			}
		}
        private void tabService_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabService.SelectedTab == tabRateDetails)
            {
                SelectButtonRateDetails();
            }
            else if (tabService.SelectedTab == tabSlabs)
            {
                SelectButtonSlabs();
            }
        }
        #endregion

        #region Framework Events
        private void ServiceView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                objLib = new CommonLibClasses();
                PrintButton.Visible = false;
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
				ShowToolTip();
				LoadSettings();
				fnShowTabPagesBasedOnSettings();
				
				InitEntities();
				PopualateTree();
				PopulateServiceGroups();
				PopulateDiscountSlabs();
				PopulateExciseDutySlabs();
				PopulateTax1Slabs();
				PopulateTax2Slabs();
				PopulateTax3Slabs();
				PopulateAddnlTaxSlabs();
				PopulateVATSlabs();
				PopulateGSTSlabs();
                if (GlobalFunctions.LanguageCulture == "en-US")
                {
                    SetSlabsCaption();
                }
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.EnableGST))
                {
                    txtSACCode.Visible = false;
                    lblSAC.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void ServiceView_atAfterInitialise()
        {
            try
            {
				NewClick();
                EnableSlabsComboBasedonSetting();
                txtCode.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredAfterInitialisation);
            }
        }
        private void ServiceView_atNewClick(object source)
        {
            try
            {
				//db = atContext.CreateContext();
                m_Service = new Service();
				m_OldService = new Service();
				entServiceSlabs = new List<ServiceSlab>();
                rbtActive.Checked = true;
                txtCode.Focus();
                SelectButtonRateDetails();
                EnableSlabsComboBasedonSetting();
                GetSeqNo();
				if(_IsFocusOnNewClick) { txtCode.Focus();
                onLoad = true;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool ServiceView_atValidate(object source)
        {
            try
            {
                if (txtCode.Text.Trim() == "") { errProvider.SetError(txtCode, MessageKeys.MsgCodeMustBeEntered); txtCode.Focus(); return false; }
                if (txtName.Text.Trim() == "") { errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered); txtName.Focus(); return false; }
                if (CmbGroup.SelectedValue == null) { errProvider.SetError(CmbGroup, MessageKeys.MsgChooseGroupUnder); CmbGroup.Focus(); return false; }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private bool ServiceView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    m_Service = new Service();
                }
                m_Service.ContextID = iContextID;
                m_Service.LocationID = GlobalFunctions.LoginLocationID;
                m_Service.LoginUserID = GlobalFunctions.LoginUserID;
                m_Service.ServiceCode = txtCode.Text;
                m_Service.ServiceName = txtName.Text;
                m_Service.FK_ServiceGroupID = CmbGroup.SelectedValue.ToString2().ToInt32();
                m_Service.Description = txtDescription.Text;
                m_Service.SAC = txtSACCode.Text;
                m_Service.Status = rbtActive.Checked;
                m_Service.PurchaseRate = txtPurchaseRate.Text.ToDecimal();
                m_Service.SalesRate = txtSalesRate.Text.ToDecimal();
                if (NewRecord)
                {
                    db.Services.AddObject(m_Service);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_Service, EntityState.Modified);
                }

                #region Discount Slabs
                //**ServiceSlab Purchase Discount Section**//
                if (NewRecord)
                {
                    m_ServiceSlabPurDiscount = new ServiceSlab();
                }
                m_ServiceSlabPurDiscount.ContextID = iContextID;
                m_ServiceSlabPurDiscount.LocationID = GlobalFunctions.LoginLocationID;
                m_ServiceSlabPurDiscount.LoginUserID = GlobalFunctions.LoginUserID;
                if (CmbPurDiscount.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_ServiceSlabPurDiscount.FK_SlabID = CmbPurDiscount.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_ServiceSlabPurDiscount.FK_SlabID = null;
                }
                m_ServiceSlabPurDiscount.FK_MVSlabTypeID = (int)ENMVMTSlabType.Discount;
                m_ServiceSlabPurDiscount.FK_MVTransactionTypeID = (int)ENMVMTTransactionType.ServicePurchaseInvoice;
                m_ServiceSlabPurDiscount.FK_ServiceID = m_Service.id;
                if (NewRecord)
                {
                    db.ServiceSlabs.AddObject(m_ServiceSlabPurDiscount);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_ServiceSlabPurDiscount, EntityState.Modified);
                }

                //**ServiceSlab Sales Discount Section**//
                if (NewRecord)
                {
                    m_ServiceSlabSalesDiscount = new ServiceSlab();
                }
                m_ServiceSlabSalesDiscount.ContextID = iContextID;
                m_ServiceSlabSalesDiscount.LocationID = GlobalFunctions.LoginLocationID;
                m_ServiceSlabSalesDiscount.LoginUserID = GlobalFunctions.LoginUserID;
                if (CmbSalesDiscount.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_ServiceSlabSalesDiscount.FK_SlabID = CmbSalesDiscount.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_ServiceSlabSalesDiscount.FK_SlabID = null;
                }
                m_ServiceSlabSalesDiscount.FK_MVSlabTypeID = (int)ENMVMTSlabType.Discount;
                m_ServiceSlabSalesDiscount.FK_MVTransactionTypeID = (int)ENMVMTTransactionType.ServiceSalesInvoice;
                m_ServiceSlabSalesDiscount.FK_ServiceID = m_Service.id;
                if (NewRecord)
                {
                    db.ServiceSlabs.AddObject(m_ServiceSlabSalesDiscount);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_ServiceSlabSalesDiscount, EntityState.Modified);
                }
                #endregion

                #region ExciseDuty Slabs
                //**ServiceSlab Purchase ExciseDuty Section**//
                if (NewRecord)
                {
                    m_ServiceSlabPurExciseDuty = new ServiceSlab();
                }
                m_ServiceSlabPurExciseDuty.ContextID = iContextID;
                m_ServiceSlabPurExciseDuty.LocationID = GlobalFunctions.LoginLocationID;
                m_ServiceSlabPurExciseDuty.LoginUserID = GlobalFunctions.LoginUserID;
                if (CmbPurExciseDuty.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_ServiceSlabPurExciseDuty.FK_SlabID = CmbPurExciseDuty.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_ServiceSlabPurExciseDuty.FK_SlabID = null;
                }
                m_ServiceSlabPurExciseDuty.FK_MVSlabTypeID = (int)ENMVMTSlabType.ExciseDuty;
                m_ServiceSlabPurExciseDuty.FK_MVTransactionTypeID = (int)ENMVMTTransactionType.ServicePurchaseInvoice;
                m_ServiceSlabPurExciseDuty.FK_ServiceID = m_Service.id;
                if (NewRecord)
                {
                    db.ServiceSlabs.AddObject(m_ServiceSlabPurExciseDuty);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_ServiceSlabPurExciseDuty, EntityState.Modified);
                }

                //**ServiceSlab Sales ExciseDuty Section**//
                if (NewRecord)
                {
                    m_ServiceSlabSalesExciseDuty = new ServiceSlab();
                }
                m_ServiceSlabSalesExciseDuty.ContextID = iContextID;
                m_ServiceSlabSalesExciseDuty.LocationID = GlobalFunctions.LoginLocationID;
                m_ServiceSlabSalesExciseDuty.LoginUserID = GlobalFunctions.LoginUserID;
                if (CmbSalesExciseDuty.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_ServiceSlabSalesExciseDuty.FK_SlabID = CmbSalesExciseDuty.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_ServiceSlabSalesExciseDuty.FK_SlabID = null;
                }
                m_ServiceSlabSalesExciseDuty.FK_MVSlabTypeID = (int)ENMVMTSlabType.ExciseDuty;
                m_ServiceSlabSalesExciseDuty.FK_MVTransactionTypeID = (int)ENMVMTTransactionType.ServiceSalesInvoice;
                m_ServiceSlabSalesExciseDuty.FK_ServiceID = m_Service.id;
                if (NewRecord)
                {
                    db.ServiceSlabs.AddObject(m_ServiceSlabSalesExciseDuty);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_ServiceSlabSalesExciseDuty, EntityState.Modified);
                }
                #endregion

                #region Tax1 Slabs
                //**ServiceSlab Purchase Tax1 Section**//
                if (NewRecord)
                {
                    m_ServiceSlabPurTax1 = new ServiceSlab();
                }
                m_ServiceSlabPurTax1.ContextID = iContextID;
                m_ServiceSlabPurTax1.LocationID = GlobalFunctions.LoginLocationID;
                m_ServiceSlabPurTax1.LoginUserID = GlobalFunctions.LoginUserID;
                if (CmbPurTax1.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_ServiceSlabPurTax1.FK_SlabID = CmbPurTax1.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_ServiceSlabPurTax1.FK_SlabID = null;
                }
                m_ServiceSlabPurTax1.FK_MVSlabTypeID = (int)ENMVMTSlabType.TAX1;
                m_ServiceSlabPurTax1.FK_MVTransactionTypeID = (int)ENMVMTTransactionType.ServicePurchaseInvoice;
                m_ServiceSlabPurTax1.FK_ServiceID = m_Service.id;
                if (NewRecord)
                {
                    db.ServiceSlabs.AddObject(m_ServiceSlabPurTax1);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_ServiceSlabPurTax1, EntityState.Modified);
                }

                //**ServiceSlab Sales Tax1 Section**//
                if (NewRecord)
                {
                    m_ServiceSlabSalesTax1 = new ServiceSlab();
                }
                m_ServiceSlabSalesTax1.ContextID = iContextID;
                m_ServiceSlabSalesTax1.LocationID = GlobalFunctions.LoginLocationID;
                m_ServiceSlabSalesTax1.LoginUserID = GlobalFunctions.LoginUserID;
                if (CmbSalesTax1.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_ServiceSlabSalesTax1.FK_SlabID = CmbSalesTax1.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_ServiceSlabSalesTax1.FK_SlabID = null;
                }
                m_ServiceSlabSalesTax1.FK_MVSlabTypeID = (int)ENMVMTSlabType.TAX1;
                m_ServiceSlabSalesTax1.FK_MVTransactionTypeID = (int)ENMVMTTransactionType.ServiceSalesInvoice;
                m_ServiceSlabSalesTax1.FK_ServiceID = m_Service.id;
                if (NewRecord)
                {
                    db.ServiceSlabs.AddObject(m_ServiceSlabSalesTax1);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_ServiceSlabSalesTax1, EntityState.Modified);
                }
                #endregion

                #region Tax2 Slabs
                //**ServiceSlab Purchase Tax2 Section**//
                if (NewRecord)
                {
                    m_ServiceSlabPurTax2 = new ServiceSlab();
                }
                m_ServiceSlabPurTax2.ContextID = iContextID;
                m_ServiceSlabPurTax2.LocationID = GlobalFunctions.LoginLocationID;
                m_ServiceSlabPurTax2.LoginUserID = GlobalFunctions.LoginUserID;
                if (CmbPurTax2.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_ServiceSlabPurTax2.FK_SlabID = CmbPurTax2.SelectedValue.ToString2().ToInt32();
                }
                else 
                {
                    m_ServiceSlabPurTax2.FK_SlabID = null;
                }
                m_ServiceSlabPurTax2.FK_MVSlabTypeID = (int)ENMVMTSlabType.TAX2;
                m_ServiceSlabPurTax2.FK_MVTransactionTypeID = (int)ENMVMTTransactionType.ServicePurchaseInvoice;
                m_ServiceSlabPurTax2.FK_ServiceID = m_Service.id;
                if (NewRecord)
                {
                    db.ServiceSlabs.AddObject(m_ServiceSlabPurTax2);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_ServiceSlabPurTax2, EntityState.Modified);
                }

                //**ServiceSlab Sales Tax2 Section**//
                if (NewRecord)
                {
                    m_ServiceSlabSalesTax2 = new ServiceSlab();
                }
                m_ServiceSlabSalesTax2.ContextID = iContextID;
                m_ServiceSlabSalesTax2.LocationID = GlobalFunctions.LoginLocationID;
                m_ServiceSlabSalesTax2.LoginUserID = GlobalFunctions.LoginUserID;
                if (CmbSalesTax2.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_ServiceSlabSalesTax2.FK_SlabID = CmbSalesTax2.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_ServiceSlabSalesTax2.FK_SlabID = null;
                }
                m_ServiceSlabSalesTax2.FK_MVSlabTypeID = (int)ENMVMTSlabType.TAX2;
                m_ServiceSlabSalesTax2.FK_MVTransactionTypeID = (int)ENMVMTTransactionType.ServiceSalesInvoice;
                m_ServiceSlabSalesTax2.FK_ServiceID = m_Service.id;
                if (NewRecord)
                {
                    db.ServiceSlabs.AddObject(m_ServiceSlabSalesTax2);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_ServiceSlabSalesTax2, EntityState.Modified);
                }
                #endregion

                #region Tax3 Slabs
                //**ServiceSlab Purchase Tax3 Section**//
                if (NewRecord)
                {
                    m_ServiceSlabPurTax3 = new ServiceSlab();
                }
                m_ServiceSlabPurTax3.ContextID = iContextID;
                m_ServiceSlabPurTax3.LocationID = GlobalFunctions.LoginLocationID;
                m_ServiceSlabPurTax3.LoginUserID = GlobalFunctions.LoginUserID;
                if (CmbPurTax3.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_ServiceSlabPurTax3.FK_SlabID = CmbPurTax3.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_ServiceSlabPurTax3.FK_SlabID = null;
                }
                m_ServiceSlabPurTax3.FK_MVSlabTypeID = (int)ENMVMTSlabType.TAX3;
                m_ServiceSlabPurTax3.FK_MVTransactionTypeID = (int)ENMVMTTransactionType.ServicePurchaseInvoice;
                m_ServiceSlabPurTax3.FK_ServiceID = m_Service.id;
                if (NewRecord)
                {
                    db.ServiceSlabs.AddObject(m_ServiceSlabPurTax3);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_ServiceSlabPurTax3, EntityState.Modified);
                }

                //**ServiceSlab Sales Tax3 Section**//
                if (NewRecord)
                {
                    m_ServiceSlabSalesTax3 = new ServiceSlab();
                }
                m_ServiceSlabSalesTax3.ContextID = iContextID;
                m_ServiceSlabSalesTax3.LocationID = GlobalFunctions.LoginLocationID;
                m_ServiceSlabSalesTax3.LoginUserID = GlobalFunctions.LoginUserID;
                if (CmbSalesTax3.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_ServiceSlabSalesTax3.FK_SlabID = CmbSalesTax3.SelectedValue.ToString2().ToInt32();
                }
                else 
                {
                    m_ServiceSlabSalesTax3.FK_SlabID = null;
                }
                m_ServiceSlabSalesTax3.FK_MVSlabTypeID = (int)ENMVMTSlabType.TAX3;
                m_ServiceSlabSalesTax3.FK_MVTransactionTypeID = (int)ENMVMTTransactionType.ServiceSalesInvoice;
                m_ServiceSlabSalesTax3.FK_ServiceID = m_Service.id;
                if (NewRecord)
                {
                    db.ServiceSlabs.AddObject(m_ServiceSlabSalesTax3);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_ServiceSlabSalesTax3, EntityState.Modified);
                }
                #endregion

                #region AddnlTax Slabs
                //**ServiceSlab Purchase AddnlTax Section**//
                if (NewRecord)
                {
                    m_ServiceSlabPurAddnlTax = new ServiceSlab();
                }
                m_ServiceSlabPurAddnlTax.ContextID = iContextID;
                m_ServiceSlabPurAddnlTax.LocationID = GlobalFunctions.LoginLocationID;
                m_ServiceSlabPurAddnlTax.LoginUserID = GlobalFunctions.LoginUserID;
                if (CmbPurAddnlTax.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_ServiceSlabPurAddnlTax.FK_SlabID = CmbPurAddnlTax.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_ServiceSlabPurAddnlTax.FK_SlabID = null;
                }
                m_ServiceSlabPurAddnlTax.FK_MVSlabTypeID = (int)ENMVMTSlabType.AdditionalTax;
                m_ServiceSlabPurAddnlTax.FK_MVTransactionTypeID = (int)ENMVMTTransactionType.ServicePurchaseInvoice;
                m_ServiceSlabPurAddnlTax.FK_ServiceID = m_Service.id;
                if (NewRecord)
                {
                    db.ServiceSlabs.AddObject(m_ServiceSlabPurAddnlTax);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_ServiceSlabPurAddnlTax, EntityState.Modified);
                }

                //**ServiceSlab Sales AddnlTax Section**//
                if (NewRecord)
                {
                    m_ServiceSlabSalesAddnlTax = new ServiceSlab();
                }
                m_ServiceSlabSalesAddnlTax.ContextID = iContextID;
                m_ServiceSlabSalesAddnlTax.LocationID = GlobalFunctions.LoginLocationID;
                m_ServiceSlabSalesAddnlTax.LoginUserID = GlobalFunctions.LoginUserID;
                if (CmbSalesAddnlTax.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_ServiceSlabSalesAddnlTax.FK_SlabID = CmbSalesAddnlTax.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_ServiceSlabSalesAddnlTax.FK_SlabID = null;
                }
                m_ServiceSlabSalesAddnlTax.FK_MVSlabTypeID = (int)ENMVMTSlabType.AdditionalTax;
                m_ServiceSlabSalesAddnlTax.FK_MVTransactionTypeID = (int)ENMVMTTransactionType.ServiceSalesInvoice;
                m_ServiceSlabSalesAddnlTax.FK_ServiceID = m_Service.id;
                if (NewRecord)
                {
                    db.ServiceSlabs.AddObject(m_ServiceSlabSalesAddnlTax);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_ServiceSlabSalesAddnlTax, EntityState.Modified);
                }
                #endregion

                #region VAT Slabs
                //**ServiceSlab Purchase VAT Section**//
                if (NewRecord)
                {
                    m_ServiceSlabPurVAT = new ServiceSlab();
                }
                m_ServiceSlabPurVAT.ContextID = iContextID;
                m_ServiceSlabPurVAT.LocationID = GlobalFunctions.LoginLocationID;
                m_ServiceSlabPurVAT.LoginUserID = GlobalFunctions.LoginUserID;
                if (CmbPurVAT.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_ServiceSlabPurVAT.FK_SlabID = CmbPurVAT.SelectedValue.ToString2().ToInt32();
                }
                else 
                {
                    m_ServiceSlabPurVAT.FK_SlabID = null;
                }
                m_ServiceSlabPurVAT.FK_MVSlabTypeID = (int)ENMVMTSlabType.VAT;
                m_ServiceSlabPurVAT.FK_MVTransactionTypeID = (int)ENMVMTTransactionType.ServicePurchaseInvoice;
                m_ServiceSlabPurVAT.FK_ServiceID = m_Service.id;
                if (NewRecord)
                {
                    db.ServiceSlabs.AddObject(m_ServiceSlabPurVAT);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_ServiceSlabPurVAT, EntityState.Modified);
                }

                //**ServiceSlab Sales VAT Section**//
                if (NewRecord)
                {
                    m_ServiceSlabSalesVAT = new ServiceSlab();
                }
                m_ServiceSlabSalesVAT.ContextID = iContextID;
                m_ServiceSlabSalesVAT.LocationID = GlobalFunctions.LoginLocationID;
                m_ServiceSlabSalesVAT.LoginUserID = GlobalFunctions.LoginUserID;
                if (CmbSalesVAT.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_ServiceSlabSalesVAT.FK_SlabID = CmbSalesVAT.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_ServiceSlabSalesVAT.FK_SlabID = null;
                }
                m_ServiceSlabSalesVAT.FK_MVSlabTypeID = (int)ENMVMTSlabType.VAT;
                m_ServiceSlabSalesVAT.FK_MVTransactionTypeID = (int)ENMVMTTransactionType.ServiceSalesInvoice;
                m_ServiceSlabSalesVAT.FK_ServiceID = m_Service.id;
                if (NewRecord)
                {
                    db.ServiceSlabs.AddObject(m_ServiceSlabSalesVAT);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_ServiceSlabSalesVAT, EntityState.Modified);
                }
                #endregion

                #region GST Slabs
                //**ServiceSlab Purchase GST Section**//
                if (NewRecord)
                {
                    m_ServiceSlabPurGST = new ServiceSlab();
                }
                m_ServiceSlabPurGST.ContextID = iContextID;
                m_ServiceSlabPurGST.LocationID = GlobalFunctions.LoginLocationID;
                m_ServiceSlabPurGST.LoginUserID = GlobalFunctions.LoginUserID;
                if (CmbPurGST.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_ServiceSlabPurGST.FK_SlabID = CmbPurGST.SelectedValue.ToString2().ToInt32();
                }
                else 
                {
                    m_ServiceSlabPurGST.FK_SlabID = null;
                }
                m_ServiceSlabPurGST.FK_MVSlabTypeID = (int)ENMVMTSlabType.GST;
                m_ServiceSlabPurGST.FK_MVTransactionTypeID = (int)ENMVMTTransactionType.ServicePurchaseInvoice;
                m_ServiceSlabPurGST.FK_ServiceID = m_Service.id;
                if (NewRecord)
                {
                    db.ServiceSlabs.AddObject(m_ServiceSlabPurGST);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_ServiceSlabPurGST, EntityState.Modified);
                }

                //**ServiceSlab Sales GST Section**//
                if (NewRecord)
                {
                    m_ServiceSlabSalesGST = new ServiceSlab();
                }
                m_ServiceSlabSalesGST.ContextID = iContextID;
                m_ServiceSlabSalesGST.LocationID = GlobalFunctions.LoginLocationID;
                m_ServiceSlabSalesGST.LoginUserID = GlobalFunctions.LoginUserID;
                if (CmbSalesGST.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_ServiceSlabSalesGST.FK_SlabID = CmbSalesGST.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_ServiceSlabSalesGST.FK_SlabID = null;
                }
                m_ServiceSlabSalesGST.FK_MVSlabTypeID = (int)ENMVMTSlabType.GST;
                m_ServiceSlabSalesGST.FK_MVTransactionTypeID = (int)ENMVMTTransactionType.ServiceSalesInvoice;
                m_ServiceSlabSalesGST.FK_ServiceID = m_Service.id;
                if (NewRecord)
                {
                    db.ServiceSlabs.AddObject(m_ServiceSlabSalesGST);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_ServiceSlabSalesGST, EntityState.Modified);
                }
                #endregion

                db.SaveChanges();
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_ServiceCode"))
                    {
                        if (FirstSaveClick == true && atMessageBox.Show(MessageKeys.MsgCodeAlreadyExistsDoYouWantToFollowTheSeriesBasedOnPreviousSequence, MessageBoxButtons.YesNo) == DialogResult.No)
                        {
                            txtCode.Focus();
                            return false;
                        }
                        FirstSaveClick = false;
                        return ServiceView_atSaveClick(source, e);
                    }
                    else if (updEx.InnerException.Message.Contains("UC_ServiceName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgService + " (" + txtName.Text + ") "
                            + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                        txtName.Focus();
                        return false;
                    }
                }
                ExceptionManager.Publish(updEx);
				atMessageBox.Show(updEx, ENOperation.Save);
                return false;
            }
            catch (Exception ex)
            {
                db.DetachAllEntities();
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Save);
                return false;
            }
        }
        private bool ServiceView_atAfterSave(object source)
        {
            try
            {
				InitEntities();
				UpdateTreeView(m_Service.FK_ServiceGroupID.ToInt32());
				if(m_Service.FK_ServiceGroupID.ToInt32() != m_OldService.FK_ServiceGroupID.ToInt32())
				{
					UpdateTreeView(m_OldService.FK_ServiceGroupID.ToInt32());
				}
                NewClick();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
                return false;
            }
        }
        private void ServiceView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                try
                {
                    var _Service = m_Services.Select(x => new { id = x.id, Code = x.ServiceCode, Name = x.ServiceName }).OrderByDescending(x => x.id);
                    e.SearchEntityList = _Service;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Publish(ex);
                    atMessageBox.Show(ex, ENOperation.BeforeSearch);
                    return;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }        
        private bool ServiceView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var _Service = new { id = 0, Code = "", Name = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(_Service).id);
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
        private void ServiceView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                EnableSlabsComboBasedonSetting();
                onLoad = true;
                txtCode.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool ServiceView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.DeleteObject(m_ServiceSlabSalesGST);
                db.DeleteObject(m_ServiceSlabPurGST);
                db.DeleteObject(m_ServiceSlabSalesVAT);
                db.DeleteObject(m_ServiceSlabPurVAT);
                db.DeleteObject(m_ServiceSlabSalesAddnlTax);
                db.DeleteObject(m_ServiceSlabPurAddnlTax);
                db.DeleteObject(m_ServiceSlabSalesTax3);
                db.DeleteObject(m_ServiceSlabPurTax3);
                db.DeleteObject(m_ServiceSlabSalesTax2);
                db.DeleteObject(m_ServiceSlabPurTax2);
                db.DeleteObject(m_ServiceSlabSalesTax1);
                db.DeleteObject(m_ServiceSlabPurTax1);
                db.DeleteObject(m_ServiceSlabSalesExciseDuty);
                db.DeleteObject(m_ServiceSlabPurExciseDuty);
                db.DeleteObject(m_ServiceSlabSalesDiscount);
                db.DeleteObject(m_ServiceSlabPurDiscount);
                db.DeleteObject(m_Service);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
				ExceptionManager.Publish(ex);
				atMessageBox.Show(ex, ENOperation.Delete);
				return false;
            }
        } 
        private void ServiceView_atAfterDelete(object source)
        {
            try
            {
				InitEntities();
				UpdateTreeView(m_OldService.FK_ServiceGroupID.ToInt32());
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterDeleting);
                return;
            }
        }
        #endregion

		#region Private Method
		private void Clear()
		{
			_IsFocusOnNewClick = false;
			NewClick();
			_IsFocusOnNewClick = true;
		}
		private List<ServiceGroup> fnGetServiceGroupsUnder(int? UnderID)
		{
			try
			{
				return m_ServiceGroups.Where(x => x.FK_Under == UnderID).ToList();
			}
			catch(Exception)
			{
				throw;
			}
		}
		

		#endregion

		#region Tree Methods
		private void PopualateTree()
		{
			try
			{
				trvMenu.Nodes.Clear();
				ServiceGroup masterGroup = m_ServiceGroups.Where(x => x.FK_Under == null).SingleOrDefault();
				if(masterGroup != null)
				{
					TreeNode masterNode = new TreeNode() { Name = "G_" + masterGroup.id, Text = masterGroup.ServiceName, Tag = masterGroup, ForeColor = Color.Red };
					trvMenu.Nodes.Add(masterNode);
					trvMenu.Nodes[0].Expand();
					PopulateTreeServiceGroups(trvMenu.Nodes[0], masterGroup.id);
					PopulateTreeServices(trvMenu.Nodes[0], masterGroup.id);
				}

			}
			catch(Exception)
			{
				throw;
			}
		}
		private void UpdateTreeView(int GrpID)
		{
			string nodeName = "G_" + GrpID.ToString();
			TreeNode[] parentNode = trvMenu.Nodes.Find(nodeName, true);
			if(parentNode.Count() > 0)
			{
				parentNode[0].Nodes.Clear();
				PopulateTreeServiceGroups(parentNode[0], GrpID);
				PopulateTreeServices(parentNode[0], GrpID);
				parentNode[0].Expand();
			}

		}
		private void PopulateTreeServices(TreeNode ParentNode, int GroupID)
		{
			try
			{
				foreach(Service service in m_Services.Where(x => x.FK_ServiceGroupID == GroupID).ToList())
				{
					TreeNode tnode = new TreeNode()
					{
						Name = "S_" + service.id,
						Text = service.ServiceName,
						Tag = service,
						NodeFont = _TreeFont,
						ForeColor = Color.Blue
					};
					ParentNode.Nodes.Add(tnode);
				}
			}
			catch(Exception)
			{
				throw;
			}
		}
		private void PopulateTreeServiceGroups(TreeNode ParentNode, int? GroupID)
		{
			try
			{
				foreach(ServiceGroup servicegroup in fnGetServiceGroupsUnder(GroupID))
				{
					TreeNode tnode = new TreeNode()
					{
						Text = servicegroup.ServiceName,
						Name = "G_" + servicegroup.id,
						Tag = servicegroup,
						ForeColor = Color.Red,
						NodeFont = _TreeFont
					};
					ParentNode.Nodes.Add(tnode);
					PopulateTreeServices(tnode, servicegroup.id);
					if(GroupID != servicegroup.id)
					{
						PopulateTreeServiceGroups(tnode, servicegroup.id);
					}
					if(GroupID == 0)
					{
						ParentNode.Expand();
					}
				}
			}
			catch(Exception)
			{
				throw;
			}
		}
		private bool IsPlusMinusClicked(TreeView trv, Point location)
		{
			var hitTest = trv.HitTest(location);
			return hitTest.Location == TreeViewHitTestLocations.PlusMinus;
		}
		private void trvMenu_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
		{
			if(IsPlusMinusClicked(trvMenu, e.Location)) { return; }

			if(e.Button == MouseButtons.Right)
			{
				ContextMenu cm = CreateContextMenu(e.Node);
				cm.Show(trvMenu, e.Location);
			}
			else
			{
				if(e.Node.Tag.ToString2() != string.Empty && e.Node.Tag != null)
				{
					if(e.Node.ForeColor == Color.Blue)
					{
						ReLoadData(((Service)e.Node.Tag).id);
						this.onPopulate();
						this.AfterOnPopulate();
					}

				}
			}
		}
		private ContextMenu CreateContextMenu(TreeNode node)
		{
			try
			{
				ContextMenu contextMenuService = new ContextMenu();
				contextMenuService.MenuItems.Clear();
				if(node.ForeColor == Color.Red)
				{
					//**New**//
					MenuItem menuItemAdd = new MenuItem(MessageKeys.MsgNew);
					menuItemAdd.Click += new EventHandler(menuItemAdd_Click);
					menuItemAdd.Tag = node;
					contextMenuService.MenuItems.Add(menuItemAdd);

					//**Refresh**//
					MenuItem menuItemRefresh = new MenuItem(MessageKeys.MsgRefresh);
					menuItemRefresh.Click += new EventHandler(menuItemRefresh_Click);
					menuItemRefresh.Tag = node;
					contextMenuService.MenuItems.Add(menuItemRefresh);
				}
				else
				{
					//**Edit Branch**//
					MenuItem menuItemEdit = new MenuItem(MessageKeys.MsgEdit);
					menuItemEdit.Click += new EventHandler(menuItemEdit_Click);
					menuItemEdit.Tag = node;
					contextMenuService.MenuItems.Add(menuItemEdit);

					//**Delete Branch**//
					MenuItem menuItemDelete = new MenuItem(MessageKeys.MsgDelete);
					menuItemDelete.Click += new EventHandler(menuItemDelete_Click);
					menuItemDelete.Tag = node;
					contextMenuService.MenuItems.Add(menuItemDelete);
				}
				
				return contextMenuService;

			}
			catch(Exception)
			{
				throw;
			}
		}
		#region Context Menu Events
		void menuItemRefresh_Click(object sender, EventArgs e)
		{
			TreeNode node = (TreeNode)((MenuItem)sender).Tag;
			if(node != null && node.Tag != null)
			{
				node.Nodes.Clear();
				PopulateTreeServiceGroups(node, ((ServiceGroup)node.Tag).id);
				PopulateTreeServices(node, ((ServiceGroup)node.Tag).id);
				node.Expand();
			}
		}
		void menuItemDelete_Click(object sender, EventArgs e)
		{
			TreeNode node = (TreeNode)((MenuItem)sender).Tag;

			ReLoadData(((Service)node.Tag).id);
			this.onPopulate();
			this.AfterOnPopulate();
			DeleteClick(e);
			NewClick();
			return;
		}
		void menuItemAdd_Click(object sender, EventArgs e)
		{
			Clear();
			TreeNode node = (TreeNode)((MenuItem)sender).Tag;
			CmbGroup.SelectedValue = ((ServiceGroup)node.Tag).id;
			txtCode.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Service, 0, 0, txtCode.Text);
			txtCode.Focus();
		}
		void menuItemEdit_Click(object sender, EventArgs e)
		{
			TreeNode node = (TreeNode)((MenuItem)sender).Tag;
			ReLoadData(((Service)node.Tag).id);
			this.onPopulate();
			this.AfterOnPopulate();
			EditClick(e);
			
		}

		#endregion

        private void GrpServiceSlabs_Enter(object sender, EventArgs e)
        {

        }
		#endregion
	}
}
