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
using atACC.Payroll.SubForms;

namespace atACC.Payroll
{
    public partial class EmployeeSalaryView : SearchFormBase2
    {
        #region Private Varibales
        private EmployeeSalaryHDR m_EmployeeSalary;
        private List<EmployeeSalaryHDR> m_EmployeeSalaries;
        private List<EmployeeSalaryDTL> entEmployeeSalaryEarnings;
        private List<EmployeeSalaryDTL> entEmployeeSalaryEarningsOld;
        private List<EmployeeSalaryDTL> entEmployeeSalaryDeductions;
        private List<EmployeeSalaryDTL> entEmployeeSalaryDeductionsOld;

        atACCContextEntities db;
        CommonLibClasses objLib;
        ToolTip tooltip;
        #endregion

        #region Constructors
        public EmployeeSalaryView()
        {
            InitializeComponent();
            iContextID = Convert.ToInt32(EnContextID.PRS_EmployeeSalaryView);
        }
        #endregion

        #region Populate Events
        public void PopulatEmployeeSalaries()
        {
            try
            {
                m_EmployeeSalaries = db.EmployeeSalaryHDRs.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateSalaryComponentType()
        {
            try
            {
                cmbComponentType.DataSource = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.SalaryComponentType).OrderBy(x => x.id).ToList();
                cmbComponentType.DisplayMember = "Name";
                cmbComponentType.ValueMember = "id";
                cmbComponentType.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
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
        private void PopulateSalaryFreequency()
        {
            try
            {
                List<MasterValue> entSalaryFrequencys = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.SalaryFrequency).OrderBy(x => x.Name).ToList();
                MasterValue entSalaryFrequency = new MasterValue();
                entSalaryFrequency.id = 0;
                entSalaryFrequency.Description = MessageKeys.MsgAll;
                entSalaryFrequencys.Insert(0, entSalaryFrequency);
                objLib.fnFillCombo(ref cmbSalaryFrequency, entSalaryFrequencys, "Description", "id");
                cmbSalaryFrequency.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void fillSalaryFrequency()
        {
            if (txtName.Tag.ToInt32() != 0 && txtName.Text != string.Empty)
            {
                int entEmployeeID = txtName.Tag.ToInt32();
                int entSalaryFrequency = db.EmployeeOfficialVRLs.Where(x => x.FK_EmployeeID == entEmployeeID).SingleOrDefault().FK_SalaryFrequency.ToInt32();
                cmbSalaryFrequency.SelectedValue = entSalaryFrequency;
            }
            else
            {
                cmbSalaryFrequency.SelectedIndex = -1;
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtName, MessageKeys.MsgChooseEmployee);
                tooltip.SetToolTip(dtWithEffectFrom, MessageKeys.MsgChooseWithEffectFrom);
                tooltip.SetToolTip(txtAnnualCTC, MessageKeys.MsgEnterAnnualCTC);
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
                bsEarnings.DataSource = entEmployeeSalaryEarnings;
                gvEarnings.DataSource = null;
                ColSalaryComponentEr.DataSource = db.SalaryComponents == null ? db.SalaryComponents.ToList() : db.SalaryComponents.Where(x => x.FK_SalaryComponentType == (int)ENMVSalaryComponentType.Earning).ToList();
                ColSalaryComponentEr.DataPropertyName = "FK_SalaryComponentID";
                ColSalaryComponentEr.DisplayMember = "ComponentName";
                ColSalaryComponentEr.ValueMember = "id";
                gvEarnings.DataSource = bsEarnings;

                gvDeductions.AutoGenerateColumns = false;
                bsDeductions.DataSource = null;
                bsDeductions.DataSource = entEmployeeSalaryDeductions;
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
                m_EmployeeSalary = new EmployeeSalaryHDR();
                m_EmployeeSalaries = new List<EmployeeSalaryHDR>();
                entEmployeeSalaryEarnings = new List<EmployeeSalaryDTL>();
                entEmployeeSalaryEarningsOld = new List<EmployeeSalaryDTL>();
                entEmployeeSalaryDeductions = new List<EmployeeSalaryDTL>();
                entEmployeeSalaryDeductionsOld = new List<EmployeeSalaryDTL>();
                txtName.Focus();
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
                lblSalaryFrequency.Enabled = cmbSalaryFrequency.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                EmployeeSearchView frm = new EmployeeSearchView(e.KeyChar.ToString(), 1, 1, DateTime.Now, 0, 0);
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtName.Text = frm.SelectedEmployeeName;
                    txtName.Tag = frm.SelectedEmployeeID;
                    txtName.SelectAll();
                    e.Handled = true;
                }
                else
                {
                    txtName.Text = "";
                }
                fillSalaryFrequency();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CmbComponentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbComponentType.SelectedValue != null && cmbComponentType.SelectedValue.ToInt32() > 0)
                {
                    PopulateSalaryComponent();
                }
            }
            catch (Exception)
            {
                throw;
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
                        EmployeeSalaryDTL employeeSalaryDTL =  new EmployeeSalaryDTL
                        {
                            FK_SalaryComponentID = salaryComponents.id,
                            TB_PRS_SalaryComponent = salaryComponents,
                            FK_SalaryComponentType = salaryComponents.FK_SalaryComponentType,
                            Expression = salaryComponents.Expression,
                        };

                        if (componentType == (int)ENMVSalaryComponentType.Earning && !entEmployeeSalaryEarnings.Any(x => x.FK_SalaryComponentID == salaryComponent))
                        {
                            entEmployeeSalaryEarnings.Add(employeeSalaryDTL);
                        }
                        else if (componentType == (int)ENMVSalaryComponentType.Deduction && !entEmployeeSalaryDeductions.Any(x => x.FK_SalaryComponentID == salaryComponent))
                        {
                            entEmployeeSalaryDeductions.Add(employeeSalaryDTL);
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
        private void EmployeeSalaryView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                CommonLibClasses objLib = new CommonLibClasses();
                FnClearAll();
                PrintButton.Visible = false;
                SettingsButton.Visible = false;
                ShareButton.Visible = false;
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
        private void EmployeeSalaryView_atAfterInitialise()
        {
            try
            {
                ShowToolTip();
                PopulatEmployeeSalaries();
                PopulateSalaryComponentType();
                PopulateSalaryFreequency();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void EmployeeSalaryView_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
                FnClearAll();
                PopulatEmployeeSalaries();
                PopulateSalaryComponentType();
                PopulateSalaryFreequency();
                LoadSettings();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool EmployeeSalaryView_atValidate(object source)
        {
            try
            {
                if (txtName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtName, MessageKeys.MsgEmployeeMustBeChosen);
                    txtName.Focus();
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
        private bool EmployeeSalaryView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                #region EMP Employee Header
                m_EmployeeSalary.ContextID = iContextID;
                m_EmployeeSalary.LocationID = GlobalFunctions.LoginLocationID;
                m_EmployeeSalary.LoginUserID = GlobalFunctions.LoginUserID;
                m_EmployeeSalary.FK_EmployeeID = txtName.Tag.ToInt32();
                m_EmployeeSalary.WithEffectFrom = dtWithEffectFrom.Value.ToBegin();
                m_EmployeeSalary.AnualCTC = txtAnnualCTC.Text.ToDecimal();
                #endregion

                #region Earnings Details

                #region Removing Deleted Earnings Details
                var deletedEarningsItems = entEmployeeSalaryEarningsOld.Where(a => !entEmployeeSalaryEarnings.Any(b => a.id == b.id));
                foreach (var deletedItem in deletedEarningsItems)
                {
                    EmployeeSalaryDTL delItem = entEmployeeSalaryEarningsOld.FirstOrDefault(x => x.id == deletedItem.id);
                    db.EmployeeSalaryDTLs.DeleteObject(delItem);
                    entEmployeeSalaryEarnings.Remove(delItem);
                }
                #endregion

                foreach (EmployeeSalaryDTL earningsDTL in entEmployeeSalaryEarnings)
                {
                    if (earningsDTL.FK_SalaryComponentID > 0 && earningsDTL.Expression != null)
                    {
                        earningsDTL.ContextID = iContextID;
                        earningsDTL.LocationID = GlobalFunctions.LoginLocationID;
                        earningsDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        earningsDTL.FK_EmployeeSalaryHDRID = m_EmployeeSalary.id;
                        if (!db.EmployeeSalaryDTLs.Any(x => x.id == earningsDTL.id))
                        {
                            db.EmployeeSalaryDTLs.AddObject(earningsDTL);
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
                var deletedDeductionItems = entEmployeeSalaryDeductionsOld.Where(a => !entEmployeeSalaryDeductions.Any(b => a.id == b.id));
                foreach (var deletedItem in deletedDeductionItems)
                {
                    EmployeeSalaryDTL delItem = entEmployeeSalaryDeductionsOld.FirstOrDefault(x => x.id == deletedItem.id);
                    db.EmployeeSalaryDTLs.DeleteObject(delItem);
                    entEmployeeSalaryDeductions.Remove(delItem);
                }
                #endregion

                foreach (EmployeeSalaryDTL deductionsDTL in bsDeductions.List)
                {
                    if (deductionsDTL.FK_SalaryComponentID > 0 && deductionsDTL.Expression != null)
                    {
                        deductionsDTL.ContextID = iContextID;
                        deductionsDTL.LocationID = GlobalFunctions.LoginLocationID;
                        deductionsDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        deductionsDTL.FK_EmployeeSalaryHDRID = m_EmployeeSalary.id;
                        deductionsDTL.FK_SalaryComponentType = (int)ENMVSalaryComponentType.Deduction;
                        if (!db.EmployeeSalaryDTLs.Any(x => x.id == deductionsDTL.id))
                        {
                            db.EmployeeSalaryDTLs.AddObject(deductionsDTL);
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
                    db.EmployeeSalaryHDRs.AddObject(m_EmployeeSalary);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_EmployeeSalary, EntityState.Modified);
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
        private bool EmployeeSalaryView_atAfterSave(object source)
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
        private void EmployeeSalaryView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var mEmployee = m_EmployeeSalaries.Select(x => new { x.id, Employee = x.TB_ADM_Employee.Name, With_Effect_From = x.WithEffectFrom }).OrderByDescending(x => x.id);
                e.SearchEntityList = mEmployee;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
            }
        }
        private bool EmployeeSalaryView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mEmployeeSalary = new { id = 0, Employee = string.Empty, With_Effect_From = new DateTime?() };
                    ReLoadData(e.GetSelectedEntity().Cast(mEmployeeSalary).id);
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
            m_EmployeeSalary = db.EmployeeSalaryHDRs.Where(x => x.id == ID).SingleOrDefault();
            if (m_EmployeeSalary != null)
            {
                Employee employee = db.Employees.Where(x => x.id == m_EmployeeSalary.FK_EmployeeID).FirstOrDefault();
                txtName.Tag = employee.id;
                txtName.Text = employee.Name;

                entEmployeeSalaryEarnings = db.EmployeeSalaryDTLs.Where(x => x.FK_EmployeeSalaryHDRID == m_EmployeeSalary.id && x.FK_SalaryComponentType == (int)ENMVSalaryComponentType.Earning).ToList();
                entEmployeeSalaryEarningsOld = new List<EmployeeSalaryDTL>(entEmployeeSalaryEarnings);
                entEmployeeSalaryDeductions = db.EmployeeSalaryDTLs.Where(x => x.FK_EmployeeSalaryHDRID == m_EmployeeSalary.id && x.FK_SalaryComponentType == (int)ENMVSalaryComponentType.Deduction).ToList();
                entEmployeeSalaryDeductionsOld = new List<EmployeeSalaryDTL>(entEmployeeSalaryDeductions);
                dtWithEffectFrom.Value = m_EmployeeSalary.WithEffectFrom.ToDateTime();
                txtAnnualCTC.Value = m_EmployeeSalary.AnualCTC.Value;
                fillSalaryFrequency();
                FnBindGrid();
            }
        }
        private void EmployeeSalaryView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtName.Focus();
                lblSalaryFrequency.Enabled = cmbSalaryFrequency.Enabled = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool EmployeeSalaryView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                foreach (EmployeeSalaryDTL earningsDtl in entEmployeeSalaryEarnings)
                {
                    db.DeleteObject(earningsDtl);
                }
                foreach (EmployeeSalaryDTL deductionDtl in entEmployeeSalaryDeductions)
                {
                    db.DeleteObject(deductionDtl);
                }

                db.DeleteObject(m_EmployeeSalary);
                db.SaveChanges();
                PopulatEmployeeSalaries();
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
        private void EmployeeSalaryView_atAfterDelete(object source)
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
