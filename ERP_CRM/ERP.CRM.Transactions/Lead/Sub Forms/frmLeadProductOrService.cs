using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Entity;
using System.Text.RegularExpressions;
using System.Data.Objects;
using System.Data.SqlClient;
using System.Reflection;
using System.Net.Mail;
using System.IO;
using System.Diagnostics;
using atACC.CRM.ORM;
using atACCFramework;
using atACCFramework.ReportBases;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACC.CRM.Transactions.User_Controls;
using atACC.CRM.Masters;

namespace atACC.CRM.Transactions.Lead.Sub_Forms
{
    public partial class frmLeadProductOrService : FormBase2
    {
        #region Private Variable
        atACCContextEntities3 dbCRM;
        CommonLibClasses objLib;
        ANIHelper3 aniHelper;
        string sQtyFormat;
        string sKeyChar = "";
        List<LeadProductOrService> entLeadProductOrServices;
        LeadProductOrService entLeadProductOrService;
        DataGridViewComboBoxEditingControl cb;
        DataGridViewTextBoxEditingControl textbox;
        bool onLoad = false;
        #endregion

        #region Constructor
        public frmLeadProductOrService()
        {
            InitializeComponent();
        }
        public frmLeadProductOrService( ref List<LeadProductOrService> entLeadProductOrServiceList)
        {
            InitializeComponent();
            entLeadProductOrServices = entLeadProductOrServiceList;
            onLoad = true;
            dbCRM = atContext3.CreateContext();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper3();
            LoadSettings();
            PopulateCombos();
            BindGrid();
            onLoad = false;
        }
        #endregion

        #region Populate Methods
        private void PopulateCombos()
        {
            var items = new[] {
                      new { Text = "Product", Value = 1 },
                      new { Text = "Service", Value = 2 },
            };
            Col_Type.DisplayMember = "Text";
            Col_Type.ValueMember = "Value";
            Col_Type.DataSource = items;
        }
        private void LoadSettings()
        {
            sQtyFormat = "N" + GlobalFunctions.CompanyNoofDecimalsQty;
            col_Qty.DefaultCellStyle.Format = sQtyFormat;
        }
        private void BindGrid()
        {
            try
            {
                dgProductDetails.AutoGenerateColumns = false;
                dgProductDetails.DataSource = null;
                bindLeadProductOrService.DataSource = null;
                bindLeadProductOrService.DataSource = entLeadProductOrServices;
                dgProductDetails.DataSource = bindLeadProductOrService;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadCurrentSerialNo()
        {
            if (dgProductDetails.CurrentRow == null) { return; }
            if (!bindLeadProductOrService.AllowNew) { return; }
            dgProductDetails.CurrentRow.Cells[col_SlNo.Name].Value = dgProductDetails.CurrentRow.Cells[col_SlNo.Name].RowIndex + 1;
        }
        private void LoadFullSerialNo()
        {
            int i = 1;
            foreach (DataGridViewRow row in dgProductDetails.Rows)
            {
                row.Cells[col_SlNo.Name].Value = i;
                i = i + 1;
            }
        }
        private LeadProductOrService getCurrentProductOrService()
        {
            try
            {
                if (dgProductDetails.CurrentRow != null)
                {
                    LeadProductOrService dtl = (LeadProductOrService)dgProductDetails.CurrentRow.DataBoundItem;
                    return dtl;
                }
                else
                {
                    return null;
                }
            }
            catch (IndexOutOfRangeException)
            {
                return null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region Grid Events
        private void dgProductDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (dgProductDetails.CurrentCell.OwningColumn.Name == Col_Type.Name)
            {
                dgProductDetails.NotifyCurrentCellDirty(true);
                dgProductDetails.BeginEdit(true);
            }
        }
        private void dgProductDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dgProductDetails.CurrentRow.DataBoundItem != null)
            {
                dgProductDetails.CurrentRow.ErrorText = string.Empty;
                LeadProductOrService entLeadProductOrService = (LeadProductOrService)dgProductDetails.CurrentRow.DataBoundItem;
                if (dgProductDetails.CurrentCell.OwningColumn.Name == col_Qty.Name)
                {
                    if (e.FormattedValue.ToString().ToDouble() == 0 && e.FormattedValue.ToString() != "")
                    {
                        dgProductDetails.CurrentRow.ErrorText = MessageKeys.MsgQtyMustBeEntered;
                        e.Cancel = true;
                    }
                }
            }
        }
        private void dgProductDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }
        private void dgProductDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            try
            {
                if (e.Control is DataGridViewTextBoxEditingControl)
                {
                    DataGridViewTextBoxEditingControl textbox = (DataGridViewTextBoxEditingControl)e.Control;
                    if (textbox != null)
                    {
                        textbox.KeyPress += new KeyPressEventHandler(textbox_KeyPress);
                    }
                }
                if (e.Control is DataGridViewComboBoxEditingControl)
                {
                    cb = (DataGridViewComboBoxEditingControl)e.Control;
                    if (cb != null)
                    {
                        cb.DropDownStyle = ComboBoxStyle.DropDownList;
                        cb.AutoCompleteMode = AutoCompleteMode.Suggest;
                        cb.SelectedIndex = -1;
                        cb.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
        }
        private void dgProductDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (onLoad) { return; }
            LoadCurrentSerialNo();
        }
        private void dgProductDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (onLoad) { return; }
            LoadCurrentSerialNo();
            LoadFullSerialNo();
        }
        void textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            sKeyChar = e.KeyChar.ToString();
            if (dgProductDetails.CurrentCell.OwningColumn.Name == col_Qty.Name)
            {
                if (Char.IsDigit(e.KeyChar)) return;
                if (Char.IsControl(e.KeyChar)) return;
                if ((e.KeyChar == '.') && ((sender as TextBox).Text.Contains('.') == false)) return;
                if ((e.KeyChar == '.') && ((sender as TextBox).SelectionLength == (sender as TextBox).TextLength)) return;
                e.Handled = true;
            }
            if (dgProductDetails.CurrentCell.OwningColumn.Name == col_Product.Name)
            {
                if (e.KeyChar == (char)(Keys.Return)) { return; } 
                if (e.KeyChar == (char)(Keys.Escape)) { return; }
                if (e.KeyChar == (char)(Keys.Back)) { return; }
                if (sKeyChar == string.Empty) { return; }
                e.Handled = true;
                dgProductDetails.CurrentRow.ErrorText = "";
                LeadProductOrService leadproductorservice = getCurrentProductOrService();
                if (leadproductorservice.ProductOrService == null)
                {
                    dgProductDetails.CurrentRow.ErrorText = MessageKeys.MsgTypeMustBeSpecified;
                    return;
                }
                if (leadproductorservice.ProductOrService == 1)
                {
                    ProductSearchView frm = new ProductSearchView(sKeyChar);
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        leadproductorservice.ProductID = frm.selectedProductID;
                        leadproductorservice.ServiceID = null;
                        leadproductorservice.Code = frm.selectedProductCode;
                        dgProductDetails.CurrentCell = dgProductDetails.CurrentRow.Cells[col_Qty.Name];
                        leadproductorservice.Name = frm.selectedProductName;
                        e.Handled = true;
                    }
                    else
                    {
                        textbox.Text = "";
                    }
                }
                else
                {
                    ServiceSearchView frm = new ServiceSearchView(sKeyChar);
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        leadproductorservice.ProductID = null;
                        leadproductorservice.ServiceID = frm.selectedServiceID;
                        leadproductorservice.Code = frm.selectedServiceCode;
                        dgProductDetails.CurrentCell = dgProductDetails.CurrentRow.Cells[col_Qty.Name];
                        leadproductorservice.Name = frm.selectedServiceName;
                        e.Handled = true;
                    }
                    else
                    {
                        textbox.Text = "";
                    }
                }
            }
        }
        #endregion

        #region Form Events
        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToClearAllThisRecord, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                entLeadProductOrServices.Clear();
                BindGrid();
            }
        }
        #endregion
    }
}
