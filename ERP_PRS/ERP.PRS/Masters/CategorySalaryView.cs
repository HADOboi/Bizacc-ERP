using atACC.Common;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCORM;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace atACC.Payroll
{
    public partial class CategorySalaryView : SearchFormBase2
    {
        #region Private Varibales
        private CategorySalaryHDR m_CategorySalary;
        private List<CategorySalaryHDR> m_CategorySalarys;
        private List<CategorySalaryDTL> entCategorySalaryEarnings;
        private List<CategorySalaryDTL> entCategorySalaryEarningsOld;
        private List<CategorySalaryDTL> entCategorySalaryDeductions;
        private List<CategorySalaryDTL> entCategorySalaryDeductionsOld;

        atACCContextEntities db;
        CommonLibClasses objLib;
        ToolTip tooltip;

        #endregion

        #region Constructors 
        public CategorySalaryView()
        {
            InitializeComponent();
            iContextID = Convert.ToInt32(EnContextID.PRS_CategorySalaryView);
        }
        #endregion

        #region Populate Events
        public void PopulatCategorySalarys()
        {
            try
            {
                m_CategorySalarys = db.CategorySalaryHDRs.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateCombos()
        {
            try
            {
                cmbCategory.DataSource = db.Categorys.OrderBy(x => x.Name).ToList();
                cmbCategory.DisplayMember = "Name";
                cmbCategory.ValueMember = "id";
                cmbCategory.SelectedIndex = -1;

                cmbComponentType.DataSource = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.SalaryComponentType).OrderBy(x => x.id).ToList();
                cmbComponentType.DisplayMember = "Name";
                cmbComponentType.ValueMember = "id";
                cmbComponentType.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
            }
        }
        public void PopulateSalaryComponent()
        {
            try
            {
                int? cType = cmbComponentType.SelectedValue.ToInt32();
                cmbSalaryComponent.DataSource = db.SalaryComponents.Where(x => x.FK_SalaryComponentType == cType).OrderBy(x => x.ComponentName).ToList();
                cmbSalaryComponent.DisplayMember = "ComponentName";
                cmbSalaryComponent.ValueMember = "id";
                cmbSalaryComponent.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(cmbCategory, MessageKeys.MsgChooseCategory);
                tooltip.SetToolTip(dtWithEffectFrom, MessageKeys.MsgChooseWithEffectFrom);
                tooltip.SetToolTip(txtAnnualCTC,MessageKeys.MsgEnterAnnualCTC);
                tooltip.SetToolTip(cmbComponentType, MessageKeys.MsgChooseSalaryComponentType);
                tooltip.SetToolTip(cmbSalaryComponent, MessageKeys.MsgChooseSalaryComponent);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnBindGrid()
        {
            try
            {
                gvEarnings.AutoGenerateColumns = false;
                bsEarnings.DataSource = null;
                bsEarnings.DataSource = entCategorySalaryEarnings;
                gvEarnings.DataSource = null;
                ColSalaryComponentEr.DataSource = db.SalaryComponents == null ? db.SalaryComponents.ToList() : db.SalaryComponents.Where(x => x.FK_SalaryComponentType == (int)ENMVSalaryComponentType.Earning).ToList();
                ColSalaryComponentEr.DataPropertyName = "FK_SalaryComponentID";
                ColSalaryComponentEr.DisplayMember = "ComponentName";
                ColSalaryComponentEr.ValueMember = "id";
                gvEarnings.DataSource = bsEarnings;

                gvDeductions.AutoGenerateColumns = false;
                bsDeductions.DataSource = null;
                bsDeductions.DataSource = entCategorySalaryDeductions;
                gvDeductions.DataSource = null;
                ColSalaryComponentDed.DataSource = db.SalaryComponents == null ? db.SalaryComponents.ToList() : db.SalaryComponents.Where(x => x.FK_SalaryComponentType == (int)ENMVSalaryComponentType.Deduction).ToList();
                ColSalaryComponentDed.DataPropertyName = "FK_SalaryComponentID";
                ColSalaryComponentDed.DisplayMember = "ComponentName";
                ColSalaryComponentDed.ValueMember = "id";
                gvDeductions.DataSource = bsDeductions;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            try
            {
                objLib = new CommonLibClasses();
                m_CategorySalary = new CategorySalaryHDR();
                m_CategorySalarys = new List<CategorySalaryHDR>();
                entCategorySalaryEarnings = new List<CategorySalaryDTL>();
                entCategorySalaryEarningsOld = new List<CategorySalaryDTL>();
                entCategorySalaryDeductions = new List<CategorySalaryDTL>();
                entCategorySalaryDeductionsOld = new List<CategorySalaryDTL>();
                cmbCategory.Focus();
                FnBindGrid();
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
                string m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
                txtAnnualCTC.Format = m_NumberFormat;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void CmbComponentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbComponentType.SelectedValue != null && cmbComponentType.SelectedValue.ToInt32() > 0)
            {
                PopulateSalaryComponent();
            }
        }
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbComponentType.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbComponentType, MessageKeys.MsgChooseComponentType);
                    cmbComponentType.Focus();
                }
                else if (cmbSalaryComponent.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbSalaryComponent, MessageKeys.MsgChooseSalaryComponent);
                    dtWithEffectFrom.Focus();
                }
                else
                {
                    int salaryComponent = cmbSalaryComponent.SelectedValue.ToInt32();
                    int componentType = cmbComponentType.SelectedValue.ToInt32();
                    var salaryComponents = db.SalaryComponents.Where(x => x.id == salaryComponent).FirstOrDefault();

                    if (salaryComponents != null)
                    {
                        CategorySalaryDTL categorySalaryDTL = new CategorySalaryDTL
                        {
                            FK_SalaryComponentID = salaryComponents.id,
                            TB_PRS_SalaryComponent = salaryComponents,
                            FK_SalaryComponentType = salaryComponents.FK_SalaryComponentType,
                            Expression = salaryComponents.Expression,
                        };

                        if (componentType == (int)ENMVSalaryComponentType.Earning && !entCategorySalaryEarnings.Any(x => x.FK_SalaryComponentID == salaryComponent))
                        {
                            entCategorySalaryEarnings.Add(categorySalaryDTL);
                        }
                        else if (componentType == (int)ENMVSalaryComponentType.Deduction && !entCategorySalaryDeductions.Any(x => x.FK_SalaryComponentID == salaryComponent))
                        {
                            entCategorySalaryDeductions.Add(categorySalaryDTL);
                        }
                    }
                    FnBindGrid();
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
            }
        }
        #endregion

        #region Framework events
        private void CategorySalaryView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                CommonLibClasses objLib = new CommonLibClasses();
                FnClearAll();
                PrintButton.Visible = false;
                ShareButton.Visible = false;
                SettingsButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
                LoadSettings();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void CategorySalaryView_atAfterInitialise()
        {
            try
            {
                ShowToolTip();
                PopulatCategorySalarys();
                PopulateCombos();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void CategorySalaryView_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
                FnClearAll();
                PopulatCategorySalarys();
                PopulateCombos();
                LoadSettings();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool CategorySalaryView_atValidate(object source)
        {
            try
            {
                if (cmbCategory.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbCategory, MessageKeys.MsgCategoryMustBeChosen);
                    cmbCategory.Focus();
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
        private bool CategorySalaryView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                #region EMP Category Header
                m_CategorySalary.ContextID = iContextID;
                m_CategorySalary.LocationID = GlobalFunctions.LoginLocationID;
                m_CategorySalary.LoginUserID = GlobalFunctions.LoginUserID;
                if (cmbCategory.SelectedValue != null)
                {
                    m_CategorySalary.FK_CategoryID = cmbCategory.SelectedValue.ToString2().ToInt32();
                }
                m_CategorySalary.WithEffectFrom = dtWithEffectFrom.Value.ToBegin();
                m_CategorySalary.AnualCTC = txtAnnualCTC.Text.ToDecimal();

                #endregion

                #region Earnings Details

                #region Removing Deleted Earnings Details
                var deletedEarningsItems = entCategorySalaryEarningsOld.Where(a => !entCategorySalaryEarnings.Any(b => a.id == b.id));
                foreach (var deletedItem in deletedEarningsItems)
                {
                    CategorySalaryDTL delItem = entCategorySalaryEarningsOld.FirstOrDefault(x => x.id == deletedItem.id);
                    db.CategorySalaryDTLs.DeleteObject(delItem);
                    entCategorySalaryEarnings.Remove(delItem);
                }
                #endregion

                foreach (CategorySalaryDTL earningsDTL in entCategorySalaryEarnings)
                {
                    if (earningsDTL.FK_SalaryComponentID > 0 && earningsDTL.Expression != null)
                    {
                        earningsDTL.ContextID = iContextID;
                        earningsDTL.LocationID = GlobalFunctions.LoginLocationID;
                        earningsDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        earningsDTL.FK_CategorySalaryHDRID = m_CategorySalary.id;
                        if (!db.CategorySalaryDTLs.Any(x => x.id == earningsDTL.id))
                        {
                            db.CategorySalaryDTLs.AddObject(earningsDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(earningsDTL, EntityState.Modified);
                        }
                    }
                }
                #endregion

                #region Deduction Details

                #region Removing Deleted Deduction Details
                var deletedDeductionItems = entCategorySalaryDeductionsOld.Where(a => !entCategorySalaryDeductions.Any(b => a.id == b.id));
                foreach (var deletedItem in deletedDeductionItems)
                {
                    CategorySalaryDTL delItem = entCategorySalaryDeductionsOld.FirstOrDefault(x => x.id == deletedItem.id);
                    db.CategorySalaryDTLs.DeleteObject(delItem);
                    entCategorySalaryDeductions.Remove(delItem);
                }
                #endregion

                foreach (CategorySalaryDTL deductionsDTL in bsDeductions.List)
                {
                    if (deductionsDTL.FK_SalaryComponentID > 0 && deductionsDTL.Expression != null)
                    {
                        deductionsDTL.ContextID = iContextID;
                        deductionsDTL.LocationID = GlobalFunctions.LoginLocationID;
                        deductionsDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        deductionsDTL.FK_CategorySalaryHDRID = m_CategorySalary.id;
                        deductionsDTL.FK_SalaryComponentType = (int)ENMVSalaryComponentType.Deduction;
                        if (!db.CategorySalaryDTLs.Any(x => x.id == deductionsDTL.id))
                        {
                            db.CategorySalaryDTLs.AddObject(deductionsDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(deductionsDTL, EntityState.Modified);
                        }
                    }
                }
                #endregion

                if (NewRecord)
                {
                    db.CategorySalaryHDRs.AddObject(m_CategorySalary);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_CategorySalary, EntityState.Modified);
                }
                db.SaveChanges();
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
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
        private bool CategorySalaryView_atAfterSave(object source)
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
        private void CategorySalaryView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var mEmployee = m_CategorySalarys.Select(x => new { x.id, Category = x.TB_PRS_Category.Name, With_Effect_From = x.WithEffectFrom }).OrderByDescending(x => x.id);
                e.SearchEntityList = mEmployee;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
            }
        }
        private bool CategorySalaryView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mCategorySalary = new { id = 0, Category = string.Empty, With_Effect_From = new DateTime?() };
                    ReLoadData(e.GetSelectedEntity().Cast(mCategorySalary).id);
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
        public override void ReLoadData(int ID)
        {
            db = atContext.CreateContext();
            m_CategorySalary = db.CategorySalaryHDRs.Where(x => x.id == ID).SingleOrDefault();
            if (m_CategorySalary != null)
            {
                entCategorySalaryEarnings = db.CategorySalaryDTLs.Where(x => x.FK_CategorySalaryHDRID == m_CategorySalary.id && x.FK_SalaryComponentType == (int)ENMVSalaryComponentType.Earning).ToList();
                entCategorySalaryEarningsOld = new List<CategorySalaryDTL>(entCategorySalaryEarnings);
                entCategorySalaryDeductions = db.CategorySalaryDTLs.Where(x => x.FK_CategorySalaryHDRID == m_CategorySalary.id && x.FK_SalaryComponentType == (int)ENMVSalaryComponentType.Deduction).ToList();
                entCategorySalaryDeductionsOld = new List<CategorySalaryDTL>(entCategorySalaryDeductions);
                cmbCategory.SelectedValue = m_CategorySalary.FK_CategoryID.ToString2().ToInt32();
                dtWithEffectFrom.Value = m_CategorySalary.WithEffectFrom.ToDateTime();
                txtAnnualCTC.Value = m_CategorySalary.AnualCTC.Value;

                FnBindGrid();
            }
        }
        private void CategorySalaryView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                cmbCategory.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool CategorySalaryView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                foreach (CategorySalaryDTL earningsDtl in entCategorySalaryEarnings)
                {
                    db.DeleteObject(earningsDtl);
                }
                foreach (CategorySalaryDTL deductionDtl in entCategorySalaryDeductions)
                {
                    db.DeleteObject(deductionDtl);
                }

                db.DeleteObject(m_CategorySalary);
                db.SaveChanges();
                PopulatCategorySalarys();
                FnClearAll();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void CategorySalaryView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterDelete);
            }
        }
        #endregion
    }
}
