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
    public partial class PrefixandSuffixSettingsView : DialogBase
    {
        #region Constructor
        public PrefixandSuffixSettingsView()
        {
            InitializeComponent();
            iContextID = (int)EnContextID.ANI_PrefixandSuffixSettingsView;
        }
        #endregion

        #region private Variables
        atACCContextEntities db;
        List<MasterValue> entTransactions;
        List<MasterValue> entSalesTypes;
        List<MasterValue> entOtherTypes;
        List<MasterValue> entPurchaseTypes;
        List<MasterValue> entBranch;
        List<Branch> branches;
        CommonLibClasses objLib;
        List<DepoPrefix> entDepoPrefixSettings;
        List<DepoPrefix> entoldDepoPrefixSettings;
        #endregion

        #region Framework Events
        private void PrefixandSuffixSettingsView_atInitialise()
        {
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            populateEntities();
            PopulateCombos();
            initSettings();
            MaximizeButton.Visible = false;
            MinimizeButton.Visible = false;
        }
        private void initSettings()
        {
            entDepoPrefixSettings = db.DepoPrefixes.ToList();
            entoldDepoPrefixSettings = new List<DepoPrefix>(entDepoPrefixSettings);
            BindGrid();
        }
        private bool IsNewDepoPrefix(int iDepoPrefixID)
        {
            return db.DepoPrefixes.Where(x => x.id == iDepoPrefixID).ToList().Count() == 0;
        }
        private void GetGroupFromTransactionTypeID(int TypeID)
        { 
            
        }
        private bool PrefixandSuffixSettingsView_atOkClick(object source, OKClickEventArgs e)
        {
            try
            {
                dgPrefixAndSuffix.EndEdit();
                #region Removing Deleted Grid Items
                var aOld = entoldDepoPrefixSettings.Select(x => new { id = x.id });
                var aNew = entDepoPrefixSettings.Select(y => new { id = y.id });
                var deletedItems = aOld.Except(aNew);
                foreach (var deletedItem in deletedItems)
                {
                    DepoPrefix delItem = entoldDepoPrefixSettings.Where(x => x.id == deletedItem.id).First();
                    db.DepoPrefixes.DeleteObject(delItem);
                    entDepoPrefixSettings.Remove(delItem);
                }
                #endregion

                //Saving DepoPrefixes
                foreach (DepoPrefix PrefixSetting in entDepoPrefixSettings)
                {

                    PrefixSetting.ContextID = (int)EnContextID.ADM_SettingsView;
                    PrefixSetting.LocationID = GlobalFunctions.LoginLocationID;
                    PrefixSetting.LoginUserID = GlobalFunctions.LoginUserID;

                    if (IsNewDepoPrefix(PrefixSetting.id))
                    {

                        db.DepoPrefixes.AddObject(PrefixSetting);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(PrefixSetting, System.Data.EntityState.Modified);
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            db.SaveChanges();
            return true;
        }
        #endregion

        #region Private Methods

        //private void PopulateTypeValues()
        //{
        //    List<MasterValue> mvMasterValue = db.MasterValues.ToList();
        //    string selectedTransaction = lstTransactionType.SelectedItem.ToString2();
        //    string strTransactionType = db.InvoiceDesignForms.Where(x => x.TransactionName == selectedTransaction).Select(x => x.TransactionType).SingleOrDefault().ToString2();
        //    if (strTransactionType == "1")
        //    {
        //        //**PurchaseType**//   Selected = (city.IsSelected == true)
        //        var entPurchaseTypes = mvMasterValue.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.MTPurchaseType).ToList();
        //        var entPurchaseType = new MasterValue();
        //        entPurchaseType.id = 0;
        //        entPurchaseType.Name = MessageKeys.MsgAll;
        //        entPurchaseTypes.Insert(0, entPurchaseType);
        //        objLib.fnFillCombo(ref CmbTypewise, entPurchaseTypes, "Name", "id");
        //    }
        //    else if (strTransactionType == "2")
        //    {
        //        //**SalesType**//
        //        var entSalesTypes = mvMasterValue.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.MTSalesType).ToList();
        //        var entSalesType = new MasterValue();
        //        entSalesType.id = 0;
        //        entSalesType.Name = MessageKeys.MsgAll;
        //        entSalesTypes.Insert(0, entSalesType);
        //        objLib.fnFillCombo(ref CmbTypewise, entSalesTypes, "Name", "id");

        //    }
        //    else if (strTransactionType == "0")
        //    {



        //    }

        //}



        private void PopulateCombos()
        {
            Col_TransactionTypes.DataSource = entTransactions;
            Col_TransactionTypes.DisplayMember = "Name";
            Col_TransactionTypes.ValueMember = "id";

            Col_TransactionTypes.DataSource = entTransactions;
            Col_TransactionTypes.DisplayMember = "Name";
            Col_TransactionTypes.ValueMember = "id";



            Col_Type.DataSource = entSalesTypes;
            Col_Type.DisplayMember = "Name";
            Col_Type.ValueMember = "id";

            //Col_Branch.DataSource = entBranch;
            Col_Branch.DataSource = branches;
            Col_Branch.DisplayMember = "Name";
            Col_Branch.ValueMember = "id";
        }
        private void populateEntities()
        {
            entTransactions = db.MasterValues.Where(x => x.FK_MasterTypeID == 13).ToList();
            entSalesTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == 1035).ToList();
            entPurchaseTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == 29).ToList();
            //entBranch = db.MasterValues.Where(x => x.FK_MasterTypeID == 18).ToList();
            branches = db.Branches.Where(x => x.FK_BranchType == 295).OrderBy(x => x.id).ToList();
        }
        private void BindPrefixSettings()
        {
            dgPrefixAndSuffix.DataSource = null;
            bindprefixsetting.DataSource = null;
            dgPrefixAndSuffix.AutoGenerateColumns = false;
            bindprefixsetting.DataSource = entDepoPrefixSettings;
            dgPrefixAndSuffix.DataSource = bindprefixsetting;
        }
        private void BindGrid()
        {
            BindPrefixSettings();
        }

        #endregion

        #region Form Events
        private bool PrefixandSuffixSettingsView_atValidate(object source)
        {


            foreach (DepoPrefix PrefixSetting1 in entDepoPrefixSettings)
            {
                foreach (DepoPrefix PrefixSetting2 in entDepoPrefixSettings)
                {
                    if (PrefixSetting1 != PrefixSetting2)
                    {
                        if (PrefixSetting1.FK_DepoBranchID == PrefixSetting2.FK_DepoBranchID && PrefixSetting1.FK_TransactionTypeID == PrefixSetting2.FK_TransactionTypeID && PrefixSetting1.FK_TypeID == PrefixSetting2.FK_TypeID)
                        {

                            { errProvider.SetError(dgPrefixAndSuffix, MessageKeys.MsgCodeMustBeEntered); dgPrefixAndSuffix.Focus(); return false; }
                            //MessageBox.Show("Can't Save");
                            return false;
                        }

                    }
                }

            }
            return true;
        }
        #endregion
    }
}
