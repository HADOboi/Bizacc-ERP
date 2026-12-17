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
using System.Data.Objects;

namespace atACC.Payroll
{
    public partial class SalaryComponentView : SearchFormBase2
    {
        #region Constructor
        public SalaryComponentView()
        {
            InitializeComponent();
            iContextID = Convert.ToInt32(EnContextID.PRS_SalaryComponentView);
        }
        #endregion

        #region Private Variables
        AccountLedger Ledger;
        List<AccountGroup> m_GroupUnder;
        SalaryComponent m_SalaryComponent;
        List<SalaryComponent> m_SalaryComponents;
        atACCContextEntities db;
        ANIHelper aniHelper;
        CommonLibClasses objLib;
        ToolTip tooltip;
        #endregion

        #region Populate Events
        public void PopulateSalaryComponent()
        {
            try
            {
                m_SalaryComponents = db.SalaryComponents.ToList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterCode);
                tooltip.SetToolTip(txtShortName, MessageKeys.MsgEnterName);
                tooltip.SetToolTip(txtDescription, MessageKeys.MsgEnterDescription);
                tooltip.SetToolTip(cmbComponentType, MessageKeys.MsgChooseComponentType);
                tooltip.SetToolTip(cmbExpressionType, MessageKeys.MsgChooseExpressionType);
                tooltip.SetToolTip(rbtActive, MessageKeys.MsgActive);
                tooltip.SetToolTip(rbtInactive, MessageKeys.MsgInactive);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateGroupUnder()
        {
            try
            {
                m_GroupUnder = aniHelper.GetAccountGroups((int)ENAccountGroups.SalariesandIncentives).Where(x => x.id != 59).ToList();
                objLib.fnFillCombo(ref cmbGroupUnder, m_GroupUnder, "GroupName", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateComponentType()
        {
            try
            {
                cmbComponentType.DataSource = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.SalaryComponentType).OrderBy(x => x.id).ToList();
                cmbComponentType.DisplayMember = "Description";
                cmbComponentType.ValueMember = "id";
                cmbComponentType.SelectedIndex = 0;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateExpressionType()
        {
            try
            {
                cmbExpressionType.DataSource = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.SalaryComponentExpressionType && x.id != (int)ENMVSalaryComponentExpressionType.Percentage).OrderBy(x => x.Name).ToList();
                cmbExpressionType.DisplayMember = "Description";
                cmbExpressionType.ValueMember = "id";
                cmbExpressionType.SelectedIndex = 0;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateSystemType()
        {
            try
            {
                List<MasterValue> entSystemTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.RePaymentType).OrderBy(x => x.Name).ToList();
                MasterValue entSystemType = new MasterValue();
                entSystemType.id = 0;
                entSystemType.Description = MessageKeys.MsgNone;
                entSystemTypes.Insert(0, entSystemType);
                cmbSystemType.DataSource = entSystemTypes.ToList();
                cmbSystemType.DisplayMember = "Description";
                cmbSystemType.ValueMember = "id";
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Event
        private void txtName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                txtAccount.Text = txtName.Text;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbComponentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbComponentType.SelectedValue.ToInt32() == (int)ENMVSalaryComponentType.Earning)
            {
                cmbSystemType.Enabled = false;
                cmbSystemType.SelectedIndex = 0;
            }
            else
            {
                cmbSystemType.Enabled = true;
            }
        }
        private void cmbExpressionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbExpressionType.SelectedValue.ToInt32() == 650)
            {
                btnEditFormula.Enabled = true;
                txtExpression.Multiline = true;
                txtExpression.Height = 50;
                txtExpression.isNumeric = false;
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    lblExpression.Text = MessageKeys.MsgExpression;
                }
                else 
                {
                    lblExpression.Text = MessageKeys.MsgExpression + " :"; 
                }
                txtExpression.ReadOnly = true;
                txtExpression.Text = "";
            }
            else
            {
                btnEditFormula.Enabled = false;
                txtExpression.Multiline = false;
                txtExpression.Height = 18;
                txtExpression.isNumeric = true;
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    lblExpression.Text = MessageKeys.MsgValue;
                }
                else
                {
                    lblExpression.Text = MessageKeys.MsgValue + " :";
                }
                txtExpression.ReadOnly = false;
                txtExpression.Text = "";
            }
        }
        private void cmbSystemType_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cmbSystemType.SelectedValue.ToInt32() != 0)
            {
                txtExpression.Text = "";
                txtExpression.Enabled = false;
                cmbExpressionType.SelectedIndex = 0;
                cmbExpressionType.Enabled = false;
            }
            else 
            {
                cmbExpressionType.Enabled = txtExpression.Enabled = true;
            }
        }
        private void rbtActive_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!e.Shift && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    SaveClick();
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private void rbtInactive_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!e.Shift && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    SaveClick();
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        #endregion

        #region Framework Events
        private void SalaryComponentView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                objLib = new CommonLibClasses();
                aniHelper = new ANIHelper();
                m_SalaryComponent = new SalaryComponent();
                Ledger = new AccountLedger();
                PrintButton.Visible = false;
                ShareButton.Visible = SettingsButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void SalaryComponentView_atAfterInitialise()
        {
            try
            {
                ShowToolTip();
                PopulateGroupUnder();
                PopulateSalaryComponent();
                PopulateComponentType();
                PopulateExpressionType();
                PopulateSystemType();
                rbtActive.Checked = true;
                txtName.Focus();
                cmbComponentType_SelectedIndexChanged(null, null);
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredAfterInitialisation);
            }
        }
        private void SalaryComponentView_atNewClick(object source)
        {
            try
            {
                m_SalaryComponent = new SalaryComponent();
                db = atContext.CreateContext();
                PopulateGroupUnder();
                PopulateSalaryComponent();
                PopulateComponentType();
                PopulateExpressionType();
                PopulateSystemType();
                txtName.Focus();
                rbtActive.Checked = true;
                ShowToolTip();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileNewButtonClicked);
                return;
            }
        }
        private bool SalaryComponentView_atValidate(object source)
        {
            try
            {
                if (txtName.Text.Trim() == string.Empty) 
                { 
                    errProvider.SetError(txtName, MessageKeys.MsgCodeMustBeEntered); 
                    txtName.Focus(); 
                    return false; 
                }
                if (txtShortName.Text.Trim() == string.Empty) 
                { 
                    errProvider.SetError(txtShortName, MessageKeys.MsgNameMustBeEntered); 
                    txtShortName.Focus(); 
                    return false; 
                }
                if (cmbComponentType.Text.Trim() == string.Empty) 
                { 
                    errProvider.SetError(cmbComponentType, MessageKeys.MsgComponentTypeMustBeChosen); 
                    cmbComponentType.Focus(); 
                    return false; 
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileValidating);
                return false;
            }
        }
        private bool SalaryComponentView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    ANIHelper objHelper = new ANIHelper();
                    int CurrencyID = GlobalFunctions.CompanyCurrencyID;
                    Ledger = objHelper.CreateAccount(ref db, (int)EnContextID.PRS_SalaryComponentView, "", txtAccount.Text, cmbGroupUnder.SelectedValue.ToInt32(), CurrencyID, rbtActive.Checked ? 1 : 0); //**Create Account From Party** Using Common Solution From atACCCommon.sln//
                }
                if (!NewRecord)
                {
                    ANIHelper objHelper = new ANIHelper();
                    int CurrencyID = GlobalFunctions.CompanyCurrencyID;
                    objHelper.UpdateAccount(ref db, (int)EnContextID.PRS_SalaryComponentView, txtAccount.Text, cmbGroupUnder.SelectedValue.ToInt32(), CurrencyID, rbtActive.Checked ? 1 : 0, Ledger); //**To Update the AccountCreateion**Using Common Solution from atACCCommon.sln**//
                }
                if (NewRecord)
                {
                    m_SalaryComponent = new SalaryComponent();
                }
                m_SalaryComponent.ContextID = iContextID;
                m_SalaryComponent.LocationID = GlobalFunctions.LoginLocationID;
                m_SalaryComponent.LoginUserID = GlobalFunctions.LoginUserID;
                m_SalaryComponent.ComponentName = txtName.Text;
                m_SalaryComponent.ShortName = txtShortName.Text;
                m_SalaryComponent.FK_Account = Ledger.id;
                m_SalaryComponent.Description = txtDescription.Text;
                if (cmbComponentType.SelectedValue != null)
                {
                    m_SalaryComponent.FK_SalaryComponentType = cmbComponentType.SelectedValue.ToString2().ToInt32();
                }
                if (cmbSystemType.SelectedValue != null && cmbSystemType.SelectedValue.ToInt32() != 0)
                {
                    m_SalaryComponent.FK_SystemType = cmbSystemType.SelectedValue.ToInt32();
                }
                if (cmbExpressionType.SelectedValue != null)
                {
                    m_SalaryComponent.FK_ExpressionType = cmbExpressionType.SelectedValue.ToInt32();
                }
                m_SalaryComponent.Expression = txtExpression.Text;
                m_SalaryComponent.Status = Convert.ToInt16(rbtActive.Checked);
                
                if (NewRecord)
                {
                    db.SalaryComponents.AddObject(m_SalaryComponent);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_SalaryComponent, EntityState.Modified);
                }
                db.SaveChanges();
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_SalaryComponentName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + " "+MessageKeys.MsgSalaryComponent + " (" + txtName.Text + ") "
                            + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                        txtName.Focus();
                        return false;
                    }
                    else if (updEx.InnerException.Message.Contains("UC_SalaryComponentShortName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + " " + MessageKeys.MsgSalaryComponent + " (" + txtShortName.Text + ") "
                            + MessageKeys.MsgSameShortNameAlreadyExistsPleaseEnterDifferentShortName);
                        txtShortName.Focus();
                        return false;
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
        }
        private bool SalaryComponentView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                PopulateSalaryComponent();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
                return false;
            }
        }
        private void SalaryComponentView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var vSalaryComponent = m_SalaryComponents.Select(x => new { id = x.id, ComponentName = x.ComponentName, ShortName = x.ShortName }).OrderByDescending(x => x.id);
                e.SearchEntityList = vSalaryComponent;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredBeforeSearching);
                return;
            }
        }
        public override void ReLoadData(int ID)
        {
            try
            {
                db = atContext.CreateContext();
                m_SalaryComponent = db.SalaryComponents.Where(x => x.id == ID).SingleOrDefault();
                if (m_SalaryComponent != null)
                {
                    Ledger = db.AccountLedgers.ToList().Where(x => x.id == m_SalaryComponent.FK_Account).First();
                    int GrpUnder = db.AccountGroups.Where(x => x.id == Ledger.FK_AccountGroupID).Select(x => x.id).SingleOrDefault();

                    txtName.Text = m_SalaryComponent.ComponentName;
                    txtAccount.Text = Ledger.LedgerName;
                    cmbGroupUnder.SelectedValue = GrpUnder; 
                    txtShortName.Text = m_SalaryComponent.ShortName;
                    txtDescription.Text = m_SalaryComponent.Description;
                    if(m_SalaryComponent.FK_SalaryComponentType != null)
                    {
                        cmbComponentType.SelectedValue = m_SalaryComponent.FK_SalaryComponentType.ToString2().ToInt32();
                    }
                    if (m_SalaryComponent.FK_SystemType != null)
                    {
                        cmbSystemType.SelectedValue = m_SalaryComponent.FK_SystemType.toInt32();
                    }
                    if (m_SalaryComponent.FK_ExpressionType != null)
                    {
                        cmbExpressionType.SelectedValue = m_SalaryComponent.FK_ExpressionType.ToInt32();
                    }
                    txtExpression.Text = m_SalaryComponent.Expression;
                    if (m_SalaryComponent.Status == 1)
                    {
                        rbtActive.Checked = true;
                    }
                    else
                    {
                        rbtInactive.Checked = true;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool SalaryComponentView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vSalaryComponent = new { id = 0, ComponentName = string.Empty, ShortName = string.Empty };
                    ReLoadData(e.GetSelectedEntity().Cast(vSalaryComponent).id);
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSearching);
                return false;
            }
        }
        private void SalaryComponentView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredAfterEdit);
            }
        }
        private bool SalaryComponentView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.DeleteObject(Ledger);
                db.SalaryComponents.DeleteObject(m_SalaryComponent);
                db.SaveChanges();
                PopulateSalaryComponent();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex.Message);
               /// atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileDeleting);
                return false;
            }
        }
        private void SalaryComponentView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterDeleting);
                return;
            }
        }
        private void btnEditFormula_Click(object sender, EventArgs e)
        {
            ExpressionBuilderView frm = new ExpressionBuilderView(txtExpression.Text);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                this.txtExpression.Text = frm.txtExpression.Text;
            }
        }
        #endregion  
    }
}
