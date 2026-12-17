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
    public partial class ExpressionBuilderView : DialogBase
    {
        #region Constructor
        public ExpressionBuilderView(String expression)
        {
            InitializeComponent();
            txtExpression.Text = expression;
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
            objLib = new CommonLibClasses();
        }
        #endregion

        #region Private Variables
        ToolTip tooltip;
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper aniHelper;
        int selectionStart = 0, selectionLength = 0;
        #endregion

        #region Populate Events
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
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
                List<MasterValue> ComponentTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == 1060).OrderBy(x => x.Name).ToList();
                MasterValue ComponentType = new MasterValue();
                ComponentType.id = 0;
                ComponentType.Description = "General";
                ComponentTypes.Insert(0,ComponentType);
                objLib.fnFillCombo(ref cmbComponent,ComponentTypes,"Description","id");
                cmbComponent.SelectedIndex = 0;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateComponents()
        {
            try
            {
                if (cmbComponent.SelectedValue.ToInt32() == 0)
                {
                    var items = new[] {
                      new { Text = "LOP Leaves", id = 1 },
                      new { Text = "Over Time", id = 2 },
                      new { Text = "No Working Days", id = 3 },
                    };
                    lstComponet.DataSource = items;
                    lstComponet.DisplayMember = "Text";
                    lstComponet.ValueMember = "id";
                    if (lstComponet.Items.Count > 0)
                        lstComponet.SelectedIndex = 0;
                }
                else if (cmbComponent.SelectedValue != null && cmbComponent.SelectedValue.ToInt32() != 0)
                {
                    int componentTypeId = cmbComponent.SelectedValue.ToInt32();
                    lstComponet.DataSource = db.SalaryComponents.Where(x => x.FK_SalaryComponentType == componentTypeId).OrderBy(x => x.ComponentName).ToList();
                    lstComponet.DisplayMember = "ComponentName";
                    lstComponet.ValueMember = "id";
                    if (lstComponet.Items.Count > 0)
                        lstComponet.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        #endregion

        #region Form Event
        private void txtExpression_Click(object sender, EventArgs e)
        {
            try
            {
                selectionStart = txtExpression.SelectionStart;
                selectionLength = txtExpression.SelectionLength;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private void ExpressionBuilderView_Load(object sender, EventArgs e)
        {
            try
            {
                db = atContext.CreateContext();
                ShowToolTip();
                PopulateComponentType();
                MinimizeButton.Visible = MaximizeButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private bool ExpressionBuilderView_atValidate(object source)
        {
            try
            {
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileValidating);
                return false;
            }
        }
        private bool ExpressionBuilderView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                this.DialogResult = DialogResult.OK;
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbComponent_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateComponents();
            }
            catch (Exception)
            {  
                throw;
            }
        }
        private void lstComponet_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (lstComponet.SelectedItem != null)
                {
                    txtExpression.Focus();
                    txtExpression.AppendText(lstComponet.GetItemText(lstComponet.SelectedItem));
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool ExpressionBuilderView_atOkClick(object source, OKClickEventArgs e)
        {
            try
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ExpressionBuilderView_atCancelClick(object source, CancelClickEventArgs e)
        {
            try
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}
