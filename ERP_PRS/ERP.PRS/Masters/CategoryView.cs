using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCORM;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;

namespace atACC.Payroll
{
    public partial class CategoryView : SearchFormBase2
    {
        #region Constructor
        public CategoryView()
        {
            InitializeComponent();
            iContextID = Convert.ToInt32(EnContextID.PRS_CategoryView);
        }
        #endregion

        #region Private Variable
        Category m_Category;
        List<Category> m_Categorys;
        atACCContextEntities db;
        ToolTip tooltip;
        #endregion

        #region Populate Events
        public void PopulateCategory()
        {
            try
            {
                m_Categorys = db.Categorys.ToList();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtCode, MessageKeys.MsgEnterCode);
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterName);
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private void GetSeqNo()
        {
            try
            {
                txtCode.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Category, 0, 0, txtCode.Text);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Event
        private void txtCode_Validated(object sender, EventArgs e)
        {
            try
            {
                Category category = db.Categorys.Where(x => x.Code == txtCode.Text.Trim())
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .SingleOrDefault();
                if (category != null && txtCode.IsTextChanged())
                {
                    ReLoadData(category.id);
                    onPopulate();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtName_KeyDown(object sender, KeyEventArgs e)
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
        private void CategoryView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                m_Category = new Category();
                PrintButton.Visible = false;
                SettingsButton.Visible = false;
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void CategoryView_atAfterInitialise()
        {
            try
            {
                txtCode.Focus();
                ShowToolTip();
                PopulateCategory();
                GetSeqNo();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredAfterInitialisation);
            }
        }
        private void CategoryView_atNewClick(object source)
        {
            try
            {
                m_Category = new Category();
                db = atContext.CreateContext();
                txtCode.Focus();
                ShowToolTip();
                PopulateCategory();
                GetSeqNo();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileNewButtonClicked);
            }
        }
        private bool CategoryView_atValidate(object source)
        {
            try
            {
                if (txtCode.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtCode, MessageKeys.MsgCodeMustBeEntered);
                    txtCode.Focus();
                    return false;
                }
                if (txtName.Text.Trim()== string.Empty)
                {
                    errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered);
                    txtName.Focus();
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
        private bool CategoryView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_Category = new Category();
                }
                m_Category.ContextID = iContextID;
                m_Category.LocationID = GlobalFunctions.LoginLocationID;
                m_Category.LoginUserID = GlobalFunctions.LoginUserID;
                m_Category.Code = txtCode.Text;
                m_Category.Name = txtName.Text;
                if (NewRecord)
                {
                    db.Categorys.AddObject(m_Category);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_Category, EntityState.Modified);
                }
                db.SaveChanges();
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null && updEx.InnerException.Message.Contains("UC_CategoryCode"))
                {
                    atMessageBox.Show(MessageKeys.MsgAnother + " "+MessageKeys.MsgCategory + " (" + txtCode.Text + ") "
                        + MessageKeys.MsgWithSameCodeAlreadyExistsPleaseEnterDifferentCode);
                    txtCode.Focus();
                    return false;
                }
                if (updEx.InnerException != null && updEx.InnerException.Message.Contains("UC_CategoryName"))
                {
                    atMessageBox.Show(MessageKeys.MsgAnother + " " + MessageKeys.MsgCategory + " (" + txtCode.Text + ") "
                        + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                    txtCode.Focus();
                    return false;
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
        private bool CategoryView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                PopulateCategory();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
                return false;
            }
        }
        private void CategoryView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.SearchEntityList = m_Categorys.Select(x => new { x.id, x.Code, x.Name }).OrderByDescending(x => x.id);
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredBeforeSearching);
            }
        }
        public override void ReLoadData(int id)
        {
            try
            {
                db = atContext.CreateContext();
                m_Category = db.Categorys.Where(x => x.id == id).SingleOrDefault();
                if (m_Category != null)
                {
                    txtCode.Text = m_Category.Code;
                    txtName.Text = m_Category.Name;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private bool CategoryView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vCategory = new { id = 0, Code = string.Empty, Name = string.Empty };
                    ReLoadData(e.GetSelectedEntity().Cast(vCategory).id);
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
        private void CategoryView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtCode.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredAfterEdit);
            }
        }
        private bool CategoryView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.Categorys.DeleteObject(m_Category);
                db.SaveChanges();
                PopulateCategory();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileDeleting);
                return false;
            }
        }
        private void CategoryView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterDeleting);
            }
        }
        #endregion
    }
}
