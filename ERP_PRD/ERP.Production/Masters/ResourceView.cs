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
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using System.Data.Objects;
using System.Diagnostics;
using atACC.ProductionORM;

namespace atACC.Production.Masters
{
    public partial class ResourceView : SearchFormBase2
    {
        #region Constructor
        public ResourceView()
        {
            InitializeComponent();
            iContextID = (int)EnContextID.PRD_ResourceView;
        }
        #endregion

        #region Private Variable
        ProductionResource entResource;
        List<ProductionResource> entProductionResources;
        List<AccountLedger> entDebitAccounts;
        List<AccountLedger> entCreditAccounts;
        atACCContextEntities2 db;
        ANIHelper2 aniHelper;
        CommonLibClasses objLib = new CommonLibClasses();
        string m_NumberFormat;
        ToolTip tooltip;
        bool onLoad = true;
        #endregion

        #region Populate Events
        private void PopulateRateTariff()
        {
            try
            {
                entProductionResources = db.ProductionResources.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateAccounts()
        {
            try
            {
                entDebitAccounts = aniHelper.GetAccountLedgers(52);
                entDebitAccounts.RemoveAll(x => x.FK_AccountGroupID == (int) ENAccountGroups.DiscountGiven);
                entDebitAccounts.RemoveAll(x => x.FK_AccountGroupID == (int)ENAccountGroups.DiscountReceived);
                entDebitAccounts.RemoveAll(x => x.LedgerName.ToUpper().Contains("Round Off".ToUpper()));
                entDebitAccounts.RemoveAll(x => x.LedgerName.Contains("Agent Commission"));
                entDebitAccounts.RemoveAll(x => x.LedgerName.Contains("Salesman Commission"));
                entDebitAccounts.RemoveAll(x => x.id == (int) ENAccountLedgers.UnrealisedProfitLoss_50);

                List<AccountLedger> entAssetAccs = aniHelper.GetAccountLedgers(10);
                List<AccountLedger> entLiabilityAccs = aniHelper.GetAccountLedgers(18);
                entCreditAccounts = entAssetAccs.Union(entLiabilityAccs).ToList();
                entCreditAccounts.RemoveAll(x => x.FK_AccountGroupID == (int)ENAccountGroups.DutiesandTaxesPayable);
                entCreditAccounts.RemoveAll(x => x.FK_AccountGroupID == (int)ENAccountGroups.DutiesAndTaxesReceivable);
                entCreditAccounts.RemoveAll(x => x.FK_AccountGroupID == (int)ENAccountGroups.UnclearedReceipts);
                entCreditAccounts.RemoveAll(x => x.FK_AccountGroupID == (int)ENAccountGroups.Investments);
                entCreditAccounts.RemoveAll(x => x.LedgerName.Contains("Zakkath"));

                objLib.fnFillCombo(ref cmbDebitAccount, entDebitAccounts, "LedgerName", "id");
                objLib.fnFillCombo(ref cmbCreditAccount, entCreditAccounts, "LedgerName", "id");
                cmbDebitAccount.SelectedIndex = cmbCreditAccount.SelectedIndex = -1;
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
                txtUnit.Format = m_NumberFormat;
                txtRate.Format = m_NumberFormat;
                txtName.Format = m_NumberFormat;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void cmbCreditAccount_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Shift == false && e.KeyCode == Keys.Return)
            {
                e.Handled = true;
                SaveClick();
            }
        }
        #endregion

        #region Framework Events
        private void ResourceView_atInitialise()
        {
            try
            {
                objLib = new CommonLibClasses();
                db = atContext2.CreateContext();
                aniHelper = new ANIHelper2();
                entResource = new ProductionResource();
                PrintButton.Visible = false;
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void ResourceView_atAfterInitialise()
        {
            try
            {
                PopulateRateTariff();
                PopulateAccounts();
                LoadSettings();
                rbtActive.Checked = true;
                txtName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void ResourceView_atNewClick(object source)
        {
            try
            {
                db = atContext2.CreateContext();
                entResource = new ProductionResource();
                PopulateRateTariff();
                PopulateAccounts();
                rbtActive.Checked = true;
                txtName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
            }
        }
        private bool ResourceView_atValidate(object source)
        {
            try
            {
                if (txtName.Text == string.Empty)
                {
                    errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered);
                    txtName.Focus();
                    return false;
                }
                if (txtUnit.Text == string.Empty)
                {
                    errProvider.SetError(txtUnit, MessageKeys.MsgUnitMustBeEntered);
                    txtUnit.Focus();
                    return false;
                }
                if (cmbDebitAccount.Text == string.Empty)
                {
                    errProvider.SetError(cmbDebitAccount, MessageKeys.MsgAccountMustBeSelected);
                    cmbDebitAccount.Focus();
                    return false;
                }
                if (cmbCreditAccount.Text == string.Empty)
                {
                    errProvider.SetError(cmbCreditAccount, MessageKeys.MsgAccountMustBeSelected);
                    cmbCreditAccount.Focus();
                    return false;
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
        private bool ResourceView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    entResource = new ProductionResource();
                }
                entResource.ContextID = iContextID;
                entResource.LocationID = GlobalFunctions.LoginLocationID;
                entResource.LoginUserID = GlobalFunctions.LoginUserID;
                entResource.Name = txtName.Text;
                entResource.Unit = txtUnit.Text;
                entResource.Rate = txtRate.Value;
                entResource.FK_DebitAccountID = cmbDebitAccount.SelectedValue.ToInt32();
                entResource.FK_CreditAccountID = cmbCreditAccount.SelectedValue.ToInt32();
                entResource.Status = rbtActive.Checked;
                if (NewRecord)
                {
                    db.ProductionResources.AddObject(entResource);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(entResource, System.Data.EntityState.Modified);
                }
                db.SaveChanges();
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities2();
                if (updEx.InnerException.Message.Contains("UC_ProductionResourceName"))
                {
                    atMessageBox.Show(MessageKeys.MsgAnotherResource + " (" + txtName.Text + ") "
                        + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                    txtName.Focus();
                    return false;
                }
                ExceptionManager.Publish(updEx);
                atMessageBox.Show(updEx, ENOperation.Save);
                return false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Save);
                return false;
            }
        }
        private bool ResourceView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSave);
                return false;
            }
        }
        private void ResourceView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var vResources = entProductionResources.Select(x => new { id = x.id, Name = x.Name }).OrderByDescending(x => x.id);
                e.SearchEntityList = vResources;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }
        public override void ReLoadData(int ID)
        {
            try
            {
                db = atContext2.CreateContext();
                entResource = db.ProductionResources.Where(x => x.id == ID).SingleOrDefault();
                if (entResource != null)
                {
                    txtName.Text = entResource.Name;
                    txtUnit.Text = entResource.Unit;
                    txtRate.Value = entResource.Rate.ToDecimal();
                    cmbDebitAccount.SelectedValue = entResource.FK_DebitAccountID.ToInt32();
                    cmbCreditAccount.SelectedValue = entResource.FK_CreditAccountID.ToInt32();
                    rbtActive.Checked = entResource.Status.toBool();
                    rbtInactive.Checked = !rbtActive.Checked;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool ResourceView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vResources = new { id = 0, Name = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(vResources).id);
                }
                else
                {
                    txtName.Focus();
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
        private bool ResourceView_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtName.Focus();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Edit);
                return false;
            }
        }
        private void ResourceView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool ResourceView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.DeleteObject(entResource);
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
        private void ResourceView_atAfterDelete(object source)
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
