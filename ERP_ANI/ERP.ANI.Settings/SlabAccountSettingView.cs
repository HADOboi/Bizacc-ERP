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
namespace atACC.ANI.Settings
{
    public partial class SlabAccountSettingView :DialogBase
    {
        #region Private Variables
        List<SlabAccountSetting> entSlabAccountSettings;
        atACCContextEntities db;
        List<AccountLedger> entAccountLedgers;
        List<MasterValue> entSlabTypes;
        List<MasterValue> entTransactionTypes;
        MasterValue mvCGST, mvSGST, mvIGST,mvRoundoffSales,mvRoundoffPurchase;
        #endregion

        #region Constructor
        public SlabAccountSettingView()
        {
            db = atContext.CreateContext();
            InitializeComponent();
            iContextID = (int)EnContextID.ANI_SlabAccountSettingView;
        }
        #endregion

        #region Private Methods
        private void PopulateEntities()
        {
            entSlabAccountSettings = db.SlabAccountSettings.OrderBy(x=>x.id).ToList();
            entAccountLedgers = db.AccountLedgers.ToList();
            mvCGST = new MasterValue(); mvCGST.id = (int)ENAdditionalSlabType.CGST; mvCGST.Name = "CGST";
            mvSGST = new MasterValue(); mvSGST.id = (int)ENAdditionalSlabType.SGST; mvSGST.Name = "SGST";
            mvIGST = new MasterValue(); mvIGST.id = (int)ENAdditionalSlabType.IGST; mvIGST.Name = "IGST";
            mvRoundoffPurchase = new MasterValue(); mvRoundoffPurchase.id = (int)ENAdditionalSlabType.RoundoffPurchase; mvRoundoffPurchase.Name = "Round off Purchase";
            mvRoundoffSales = new MasterValue(); mvRoundoffSales.id =(int)ENAdditionalSlabType.RoundoffSales; mvRoundoffSales.Name = "Round off Sales";
            entSlabTypes = db.MasterValues.Where(x => x.FK_MasterTypeID ==(int)ENMasterTypeT4.MTSlabType).ToList();
            MasterValue mvGST = db.MasterValues.Where(x => x.id ==(int)ENMVMTSlabType.GST).Single();
            entSlabTypes.Remove(mvGST);
            entSlabTypes.Add(mvCGST);
            entSlabTypes.Add(mvSGST);
            entSlabTypes.Add(mvIGST);
            entSlabTypes.Add(mvRoundoffPurchase);
            entSlabTypes.Add(mvRoundoffSales);
            List<int> lstMasterValues=new List<int>(){(int)ENMVMTTransactionType.Purchase,(int)ENMVMTTransactionType.Sales
            ,(int)ENMVMTTransactionType.Receipt,(int)ENMVMTTransactionType.Payment,(int)ENMVMTTransactionType.ServiceSalesInvoice,(int)ENMVMTTransactionType.ServicePurchaseInvoice
            };
            entTransactionTypes = db.MasterValues.Where(x => lstMasterValues.Contains(x.id)).ToList();
        }
        private void PopulateCombos()
        {
            col_AccountID.DataSource = entAccountLedgers;
            col_AccountID.DisplayMember = "LedgerName";
            col_AccountID.ValueMember = "id";

            col_SlabType.DataSource = entSlabTypes;
            col_SlabType.DisplayMember = "Name";
            col_SlabType.ValueMember = "id";

            col_TransactionType.DataSource = entTransactionTypes;
            col_TransactionType.DisplayMember = "Name";
            col_TransactionType.ValueMember = "id";

        }
        private void BindGrid()
        {
            bindSlabAccount.DataSource = null;
            bindSlabAccount.DataSource = entSlabAccountSettings;
            dgSlabAccount.AutoGenerateColumns = false;
            dgSlabAccount.DataSource = bindSlabAccount;
        }
        #endregion

        #region Form Events
        private void SlabAccountSettingView_atInitialise()
        {
            PopulateEntities();
            PopulateCombos();
            BindGrid();
            MinimizeButton.Visible = false;
            MaximizeButton.Visible = false;
        }
        private bool Validate()
        {
            foreach (SlabAccountSetting objAccountSett in entSlabAccountSettings)
            {
                if (objAccountSett.FK_AccountID == null)
                {
                    atMessageBox.Show(MessageKeys.MsgAccountIDCannotBeBlank);
                    return false;
                }
            }
            return true;
        }
        private bool SlabAccountSettingView_atOkClick(object source, OKClickEventArgs e)
        {
            if (!Validate()) { return false; }
                foreach (SlabAccountSetting objAccountSett in entSlabAccountSettings)
                {
                    if (objAccountSett.FK_AccountID != null)
                    {
                        if (db.SlabAccountSettings.Where(x => x.id == objAccountSett.id).ToList().Count > 0)
                        {
                            db.ObjectStateManager.ChangeObjectState(objAccountSett, System.Data.EntityState.Modified);
                        }
                        else
                        {
                            db.SlabAccountSettings.AddObject(objAccountSett);
                        }
                    }
                }
            db.SaveChanges();
            return true;
        }
        #endregion
    }
}
